using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace RestautAppFinal.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IDishService _dishService;
        private readonly IOrderService _orderService;
        private readonly ITableService _tableService;
        private readonly ITaskService _taskService;

        public IndexModel(
            IDishService dishService,
            IOrderService orderService,
            ITableService tableService,
            ITaskService taskService)
        {
            _dishService = dishService;
            _orderService = orderService;
            _tableService = tableService;
            _taskService = taskService;
        }

        public List<DishDto> Dishes { get; private set; } = new();

        public List<TableDto> AvailableTables { get; private set; } = new();
        public List<TableDto> MyTables { get; private set; } = new();

        public List<TaskDto> MyAdminTasks { get; private set; } = new();
        public bool IsAdmin { get; private set; }

        [BindProperty(SupportsGet = true)]
        public bool OpenTablesModal { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool OpenTasksModal { get; set; }

        [TempData]
        public string? Toast { get; set; }

        public async Task OnGetAsync()
        {
            var total = Stopwatch.StartNew();

            var userId = TryGetCurrentUserId();
            IsAdmin = IsCurrentUserAdmin();

            var swDishes = Stopwatch.StartNew();
            Dishes = (await _dishService.GetAllDishesAsync()).ToList();
            swDishes.Stop();
            Console.WriteLine($"[PERF] Dishes: {swDishes.ElapsedMilliseconds} ms");

            Console.WriteLine("=== AUTH DEBUG ===");
            Console.WriteLine("IsAuthenticated = " + User.Identity?.IsAuthenticated);

            if (User?.Identity?.IsAuthenticated == true && !IsAdmin)
            {
                var swTables = Stopwatch.StartNew();
                await LoadTablesAsync(userId);
                swTables.Stop();
                Console.WriteLine($"[PERF] Tables (client): {swTables.ElapsedMilliseconds} ms");
            }
            else if (OpenTablesModal)
            {
                var swTables = Stopwatch.StartNew();
                await LoadTablesAsync(userId);
                swTables.Stop();
                Console.WriteLine($"[PERF] Tables (modal): {swTables.ElapsedMilliseconds} ms");
            }
            else
            {
                AvailableTables = new();
                MyTables = new();
            }

            if (OpenTasksModal && IsAdmin && userId.HasValue)
            {
                var swTasks = Stopwatch.StartNew();
                await LoadAdminTasksAsync(userId.Value);
                swTasks.Stop();
                Console.WriteLine($"[PERF] Tasks: {swTasks.ElapsedMilliseconds} ms");
            }
            else
            {
                MyAdminTasks = new();
            }

            total.Stop();
            Console.WriteLine($"[PERF] TOTAL /: {total.ElapsedMilliseconds} ms");
        }



        private async Task LoadTablesAsync(int? userId)
        {
            AvailableTables = await _tableService.GetAvailableTablesAsync();

            if (userId.HasValue)
                MyTables = await _tableService.GetTablesForUserAsync(userId.Value);
            else
                MyTables = new();
        }

        private async Task LoadAdminTasksAsync(int userId)
        {
            MyAdminTasks = (await _taskService.GetTasksForUserAsync(userId)).ToList();
           

        }


        private int? TryGetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : null;
        }

        private bool IsCurrentUserAdmin()
        {
            if (User?.Identity?.IsAuthenticated != true) return false;

            if (User.IsInRole("Admin")) return true;

            var role = User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("role");
            return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }


        public async Task<IActionResult> OnPostReserveTableAsync(int tableNum)
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                var returnUrl = Url.Page("/Index", new { openTablesModal = true });
                return RedirectToPage("/Register", new { returnUrl });
            }

            var userId = TryGetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var reserved = await _tableService.ReserveTableAsync(tableNum, userId.Value);

            Toast = reserved == null
                ? "❌ Table indisponible."
                : $"✅ Table réservée : N° {tableNum}";

            return RedirectToPage("/Index", new { openTablesModal = true });
        }

        public async Task<IActionResult> OnPostReleaseTableAsync(int tableNum)
        {
            if (User?.Identity?.IsAuthenticated != true)
                return RedirectToPage("/Index");

            var userId = TryGetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var released = await _tableService.ReleaseTableAsync(tableNum, userId.Value);

            Toast = released == null
                ? "❌ Vous ne pouvez pas libérer cette table."
                : $"✅ Table libérée : N° {tableNum}";

            return RedirectToPage("/Index", new { openTablesModal = true });
        }

        public async Task<IActionResult> OnPostOrderAsync(string dishName, bool takeaway = false)
        {
            dishName = dishName?.Trim();
            if (string.IsNullOrWhiteSpace(dishName))
            {
                Toast = "❌ Nom du plat invalide.";
                return RedirectToPage("/Index");
            }

            if (User?.Identity?.IsAuthenticated != true)
            {
                var returnUrl = Url.Page("/Index");
                return RedirectToPage("/Register", new { returnUrl });
            }

            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var userId))
                return Unauthorized();

            int? reservedTableNum = null;

            try
            {
                if (!takeaway)
                {
                    var reserved = await _tableService.ReserveFirstAvailableTableAsync(userId);
                    if (reserved == null)
                        throw new InvalidOperationException("Aucune table disponible pour le moment.");

                    reservedTableNum = reserved.TableNum;
                }

                await _orderService.PlaceOrderAsync(userId, dishName, takeaway);

                Toast = reservedTableNum.HasValue
                    ? $"✅ Commande enregistrée : {dishName} | Table réservée : N° {reservedTableNum.Value}"
                    : $"✅ Commande enregistrée : {dishName}";
            }
            catch (Exception ex)
            {
                if (reservedTableNum.HasValue)
                {
                    try { await _tableService.ReleaseTableAsync(reservedTableNum.Value, userId); }
                    catch { /* ignore */ }
                }

                Toast = $"❌ {ex.Message}";
            }

            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostUpdateTaskStateAsync(DateTime startDate, int userId, string state)
        {
            if (!IsCurrentUserAdmin())
                return Forbid();

            var me = TryGetCurrentUserId();
            if (!me.HasValue || me.Value != userId)
                return Unauthorized();

            var allowed = new[] { "todo", "inprogress", "done" };
            state = (state ?? "").Trim().ToLower();
            if (!allowed.Contains(state))
            {
                Toast = "❌ Valeur d'état invalide.";
                return RedirectToPage("/Index", new { openTasksModal = true });
            }

            var ok = await _taskService.UpdateTaskStateAsync(startDate, userId, state);

            Toast = ok ? "✅ État de la tâche mis à jour." : "❌ Tâche introuvable.";
            return RedirectToPage("/Index", new { openTasksModal = true });
        }


        public string? ToImageSrc(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            return $"data:image/*;base64,{Convert.ToBase64String(bytes)}";
        }

        public async Task<IActionResult> OnGetDishImageAsync(string name)
        {
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name)) return NotFound();

            var img = await _dishService.GetDishImageAsync(name);
            if (img == null || img.Length == 0) return NotFound();

            return File(img, "image/jpeg");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Pages
{
    [Authorize(Roles = "Manager")]
    public class TasksModel : PageModel
    {
        private readonly ITaskService _taskService;
        private readonly IUserService _userService;

        public TasksModel(ITaskService taskService, IUserService userService)
        {
            _taskService = taskService;
            _userService = userService;
        }

        public List<TaskDto> Tasks { get; set; } = new();

        public List<UserDto> Users { get; set; } = new();

        [BindProperty]
        public TaskDto NewTask { get; set; } = new();


        [BindProperty]
        public DateTime CurrentStartDate { get; set; }

        [BindProperty]
        public int CurrentUserId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            Tasks = (await _taskService.GetAllTasksAsync()).ToList();
            Users = (await _userService.GetAdminsAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            if (!ModelState.IsValid)
            {
                Tasks = (await _taskService.GetAllTasksAsync()).ToList();
                Users = (await _userService.GetAdminsAsync()).ToList();
                return Page();
            }

            try
            {
                await _taskService.CreateTaskAsync(NewTask);
                return RedirectToPage();
            }
            catch (ArgumentException ex) when (ex.Message.Contains("antérieure"))
            {
                ModelState.AddModelError("", "La date de début doit être antérieure à la date de fin.");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Conflit") || ex.Message.Contains("conflit"))
            {
                ModelState.AddModelError("", "Conflit de planning pour cet utilisateur.");
            }

            Tasks = (await _taskService.GetAllTasksAsync()).ToList();
            Users = (await _userService.GetAdminsAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            if (CurrentUserId <= 0 || CurrentStartDate == default)
            {
                ModelState.AddModelError("", "Clé de tâche invalide (StartDate/UserId).");
                Tasks = (await _taskService.GetAllTasksAsync()).ToList();
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }

            // Forcer la clé : on ne modifie pas StartDate/UserId
            NewTask.UserId = CurrentUserId;
            NewTask.StartDate = CurrentStartDate;

            if (!ModelState.IsValid)
            {
                Tasks = (await _taskService.GetAllTasksAsync()).ToList();
                Users = (await _userService.GetAllUsersAsync()).ToList();
                return Page();
            }

            try
            {
                var updatedTask = await _taskService.UpdateTaskAsync(CurrentStartDate, CurrentUserId, NewTask);
                if (updatedTask == null)
                    ModelState.AddModelError("", "Tâche introuvable.");
                else
                    return RedirectToPage();
            }
            catch (ArgumentException ex) when (ex.Message.Contains("antérieure"))
            {
                ModelState.AddModelError("", "La date de début doit être antérieure à la date de fin.");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Conflit") || ex.Message.Contains("conflit"))
            {
                ModelState.AddModelError("", "Conflit de planning pour cet utilisateur.");
            }

            Tasks = (await _taskService.GetAllTasksAsync()).ToList();
            Users = (await _userService.GetAdminsAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(DateTime startDate, int userId)
        {
            if (!await IsUserManagerAsync()) return Forbid();

            var result = await _taskService.DeleteTaskAsync(startDate, userId);
            if (!result)
                TempData["ErrorMessage"] = "Échec de la suppression de la tâche.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostNotifyOverdueAsync()
        {
            if (!await IsUserManagerAsync()) return Forbid();

            await _taskService.SendOverdueTaskNotificationsAsync();
            TempData["SuccessMessage"] = "Les notifications pour les tâches en retard ont été envoyées.";
            return RedirectToPage();
        }

        private async Task<bool> IsUserManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return false;

            var user = await _userService.GetUserByIdAsync(userId);
            return user?.Role == "Manager";
        }
    }
}

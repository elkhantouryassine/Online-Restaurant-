using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class TaskService : ITaskService
    {
        private readonly RestautDb2Context _context;
        private readonly IEmailService _emailService;

        private static readonly DateTime MaxSqlDate = new DateTime(9999, 12, 31, 23, 59, 59);

        public TaskService(RestautDb2Context context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private static TaskDto ToDto(Models.Task task) => new()
        {
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            Description = task.Description,
            UserId = task.UserId,
            UserName = task.User?.Username ?? "Inconnu",
            State = task.State
        };

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks
                .Include(t => t.User)
                .AsNoTracking()
                .ToListAsync();

            return tasks.Select(ToDto).ToList();
        }

        public async Task<TaskDto?> GetTaskAsync(DateTime startDate, int userId)
        {
            var task = await _context.Tasks
                .Include(t => t.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.StartDate == startDate && t.UserId == userId);

            return task == null ? null : ToDto(task);
        }

        public async Task<TaskDto> CreateTaskAsync(TaskDto dto)
        {
            dto.State = "todo";

            if (dto.EndDate.HasValue && dto.StartDate >= dto.EndDate.Value)
                throw new ArgumentException("La date de début doit être antérieure à la date de fin.");

            var dtoEnd = dto.EndDate ?? MaxSqlDate;

            
            var hasConflict = await _context.Tasks
                .AsNoTracking()
                .Where(t => t.UserId == dto.UserId)
                .AnyAsync(t =>
                    t.StartDate < dtoEnd &&
                    dto.StartDate < (t.EndDate ?? MaxSqlDate)
                );

            if (hasConflict)
                throw new InvalidOperationException("Conflit de planning : une autre tâche existe déjà dans cette période pour cet utilisateur.");

            var task = new Models.Task
            {
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Description = dto.Description,
                UserId = dto.UserId,
                State = dto.State
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            await _context.Entry(task).Reference(t => t.User).LoadAsync();
            return ToDto(task);
        }

        public async Task<TaskDto?> UpdateTaskAsync(DateTime startDate, int userId, TaskDto dto)
        {
            var task = await _context.Tasks
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.StartDate == startDate && t.UserId == userId);

            if (task == null) return null;

            dto.StartDate = startDate;
            dto.UserId = userId;

            if (dto.EndDate.HasValue && startDate >= dto.EndDate.Value)
                throw new ArgumentException("La date de début doit être antérieure à la date de fin.");

            var dtoEnd = dto.EndDate ?? MaxSqlDate;

            var hasConflict = await _context.Tasks
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .Where(t => !(t.StartDate == startDate && t.UserId == userId)) // ignorer la tâche courante
                .AnyAsync(t =>
                    t.StartDate < dtoEnd &&
                    startDate < (t.EndDate ?? MaxSqlDate)
                );

            if (hasConflict)
                throw new InvalidOperationException("Conflit de planning : une autre tâche existe déjà dans cette période pour cet utilisateur.");

            task.EndDate = dto.EndDate;
            task.Description = dto.Description;
            task.State = dto.State;

            await _context.SaveChangesAsync();
            return ToDto(task);
        }

        public async Task<bool> DeleteTaskAsync(DateTime startDate, int userId)
        {
            var task = await _context.Tasks.FindAsync(startDate, userId);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async System.Threading.Tasks.Task SendOverdueTaskNotificationsAsync()
        {
            var now = DateTime.Now;

            var overdue = await _context.Tasks
                .Include(t => t.User)
                .Where(t => t.State == "todo" && t.EndDate.HasValue && t.EndDate.Value < now)
                .ToListAsync();

            foreach (var t in overdue)
            {
                if (!string.IsNullOrEmpty(t.User?.Email))
                {
                    await _emailService.SendEmailAsync(
                        t.User.Email,
                        "Tâche en retard",
                        $"Bonjour {t.User.Username},\nVotre tâche du {t.StartDate:d} est en retard."
                    );
                }
            }
        }

        public async Task<IEnumerable<TaskDto>> GetTasksForUserAsync(int userId)
        {
            var tasks = await _context.Tasks
                .Include(t => t.User)
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.StartDate)
                .ToListAsync();

            return tasks.Select(ToDto).ToList();
        }

        public async Task<bool> UpdateTaskStateAsync(DateTime startDate, int userId, string state)
        {
            var task = await _context.Tasks.FindAsync(startDate, userId);
            if (task == null) return false;

            task.State = state;
            await _context.SaveChangesAsync();
            return true;
        }


    }
}

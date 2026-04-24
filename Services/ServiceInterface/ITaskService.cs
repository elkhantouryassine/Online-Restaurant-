using RestautAppFinal.DTOs;

namespace RestautAppFinal.Services.ServiceInterface
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto?> GetTaskAsync(DateTime startDate, int userId);
        Task<TaskDto> CreateTaskAsync(TaskDto dto);
        Task<TaskDto?> UpdateTaskAsync(DateTime startDate, int userId, TaskDto dto);
        Task<bool> DeleteTaskAsync(DateTime startDate, int userId);
        Task SendOverdueTaskNotificationsAsync();

        Task<IEnumerable<TaskDto>> GetTasksForUserAsync(int userId);
        Task<bool> UpdateTaskStateAsync(DateTime startDate, int userId, string state);

    }
}

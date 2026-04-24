using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestautAppFinal.DTOs;
using RestautAppFinal.Services.ServiceInterface;

namespace RestauAppFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IUserService _userService;

        public TasksController(ITaskService taskService, IUserService userService)
        {
            _taskService = taskService;
            _userService = userService;
        }

        private async Task EnsureManagerAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException();

            var user = await _userService.GetUserByIdAsync(userId);
            if (user?.Role != "Manager")
                throw new UnauthorizedAccessException("Accès réservé au Manager.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            await EnsureManagerAsync();
            return Ok(await _taskService.GetAllTasksAsync());
        }

        [HttpGet("{startDate:datetime}/{userId}")]
        public async Task<ActionResult<TaskDto>> Get(DateTime startDate, int userId)
        {
            await EnsureManagerAsync();
            var task = await _taskService.GetTaskAsync(startDate, userId);
            return task == null ? NotFound() : Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> Create(TaskDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var task = await _taskService.CreateTaskAsync(dto);
                return CreatedAtAction(nameof(Get), new { startDate = task.StartDate, userId = task.UserId }, task);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("antérieure"))
            {
                return BadRequest("La date de début doit être antérieure à la date de fin.");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("conflit"))
            {
                return BadRequest("Conflit de planning pour cet utilisateur.");
            }
        }

        [HttpPut("{startDate:datetime}/{userId}")]
        public async Task<ActionResult<TaskDto>> Update(DateTime startDate, int userId, TaskDto dto)
        {
            await EnsureManagerAsync();
            try
            {
                var task = await _taskService.UpdateTaskAsync(startDate, userId, dto);
                return task == null ? NotFound() : Ok(task);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("antérieure"))
            {
                return BadRequest("La date de début doit être antérieure à la date de fin.");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("conflit"))
            {
                return BadRequest("Conflit de planning pour cet utilisateur.");
            }
        }

        [HttpDelete("{startDate:datetime}/{userId}")]
        public async Task<IActionResult> Delete(DateTime startDate, int userId)
        {
            await EnsureManagerAsync();
            var result = await _taskService.DeleteTaskAsync(startDate, userId);
            return result ? NoContent() : NotFound();
        }

        [HttpPost("notify-overdue")]
        public async Task<IActionResult> NotifyOverdue()
        {
            await EnsureManagerAsync();
            await _taskService.SendOverdueTaskNotificationsAsync();
            return Ok("Notifications envoyées.");
        }
    }
}

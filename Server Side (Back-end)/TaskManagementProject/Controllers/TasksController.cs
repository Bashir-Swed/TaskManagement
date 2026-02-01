using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagementProject.BLL;
using TaskManagementProject.BLL.Services;
using TaskManagementProject.DAL.DTOs.Task;

namespace TaskManagementProject.Controllers {

    [ApiController]
    [Route("/api/v1/tasks")]
    public class TasksController : ControllerBase {
        private readonly TaskService _taskService;

        public TasksController(TaskService taskService) {
            _taskService = taskService;
        }


        [HttpPost("")]
        public ActionResult<int?> AddNewTask(NewTaskDTO task) {
            try {
                return Ok(_taskService.AddNewTask(task));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpDelete("{taskID}/{userID}")]
        public ActionResult<bool> DeleteTaskByID(int taskID, int userID) {
            try {
                return Ok(_taskService.DeleteTaskByID(taskID, userID));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpPut("")]
        public ActionResult<bool> UpdateTask(TaskDTO task) {
            try {
                return Ok(_taskService.UpdateTask(task));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("exists/{taskID}/{userID}")]
        public ActionResult<bool> DoesTaskExistByID(int taskID, int userID) {
            try {
                return Ok(_taskService.DoesTaskExistByID(taskID, userID));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("{taskID}/{userID}")]
        public ActionResult<TaskDTO?> GetTaskByID(int taskID, int userID) {
            try {
                return Ok(_taskService.GetTaskByID(taskID, userID));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("{userID}")]
        public ActionResult<IEnumerable<TaskDTO>?> GetAllTasks(int userID, [FromQuery] int page = 1, [FromQuery] int limit = 100) {
            try {
                return Ok(_taskService.GetAllTasks(userID,page,limit));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }
    }
}

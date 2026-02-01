using Microsoft.AspNetCore.Mvc;
using TaskManagementProject.BLL;
using TaskManagementProject.BLL.Services;
using TaskManagementProject.DAL.DTOs.User;


namespace TaskManagementProject.Controllers {

    [ApiController]
    [Route("/api/v1/users")]
    public class UsersController : ControllerBase {
        private readonly UserService _userService;

        public UsersController(UserService userService) { 
            _userService = userService;
        }


        [HttpPost("")]
        public ActionResult<int?> AddNewUser(NewUserDTO newUser) {
            try {
                return Ok(_userService.AddNewUser(newUser));
            } catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpPut("change-password")]
        public ActionResult<bool> ChangePassword(ChangePasswordDTO user) {
            try {
                return Ok(_userService.ChangePassword(user));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("exists/{userID}")]
        public ActionResult<bool> DoesUserExistByID(int userID) {
            try {
                return Ok(_userService.DoesUserExistByID(userID));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }


        [HttpGet("exists/{username}/{password}")]
        public ActionResult<bool> DoesUserExistByUsernameAndPassword(string username,string password) {
            try {
                return Ok(_userService.DoesUserExistByUsernameAndPassword(username, password));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("{userID}")]
        public ActionResult<UserDTO?> GetUserByID(int userID) {
            try {
                return Ok(_userService.GetUserByID(userID));
            }
            catch (CustomValidationException ex) {
                return BadRequest(new BadRequestResponseBody(ex.Message));
            }
            catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
            }
        }

        [HttpGet("{username}/{password}")]
        public ActionResult<UserDTO?> GetUserByUsernameAndPassword(string username,string password) {
            try {
                return Ok(_userService.GetUserByUsernameAndPassword(username,password));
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

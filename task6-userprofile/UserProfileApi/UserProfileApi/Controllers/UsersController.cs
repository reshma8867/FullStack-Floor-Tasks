using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserProfileApi.Interfaces;

namespace UserProfileApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(
            IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{guid}")]
        public async Task<IActionResult> GetUser(Guid guid)
        {
            var user =
                await _userService.GetUser(guid);

            if (user == null)
            {
                return NotFound(
                    "User not found");
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPost("{guid}/upload")]
        public async Task<IActionResult>
            UploadProfilePicture(
            Guid guid,
            IFormFile file)
        {
            try
            {
                var result =
                    await _userService
                    .UploadProfilePicture(
                        guid,
                        file,
                        User,
                        Request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
using tripbuddy.Models;
using tripbuddy.DTOs;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;


namespace tripbuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;

        public UserController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("current")]
        public async Task<ActionResult<User>> GetCurrentUser()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            return Ok(user);
        }

        [HttpGet]
        public async Task<ActionResult<User>> GetUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updatedUserDto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (updatedUserDto.FirstName != null)
                user.FirstName = updatedUserDto.FirstName;

            if (updatedUserDto.LastName != null)
                user.LastName = updatedUserDto.LastName;

            if (updatedUserDto.Bio != null)
                user.Bio = updatedUserDto.Bio;

            if (updatedUserDto.ProfilePictureURI != null)
                user.ProfilePictureURI = updatedUserDto.ProfilePictureURI;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCurrentUser()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }
    }
}

using Dashboard.API.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.API.DataAccess.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> GetInfo()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            //var userVM = new ApplicationUserVM()
            //{
            //    Address = user.Address,
            //    Email = user.Email!,
            //    Name = user.Name,
            //    PhoneNumber = user.PhoneNumber
            //};

            var userResponse = user.Adapt<ApplicationUserRequest>();

            return Ok(userResponse);
        }

        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ApplicationUserRequest userRequest)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            user.Name = userRequest.Name;
            user.PhoneNumber = userRequest.PhoneNumber;
            user.Address = userRequest.Address;

            //var adabtedUser = userVM.Adapt<ApplicationUser>();

            await _userManager.UpdateAsync(user);

            return CreatedAtAction("GetInfo", new
            {
                success_notification= "Update Profile"
            });
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ApplicationUserRequest userRequest)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            if (userRequest.CurrentPassword is null || userRequest.NewPassword is null)
                return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, userRequest.CurrentPassword, userRequest.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);
            else
                return CreatedAtAction("GetInfo", new
                {
                    success_notification = "Update Password Profile"
                });
            
        }
    }
}

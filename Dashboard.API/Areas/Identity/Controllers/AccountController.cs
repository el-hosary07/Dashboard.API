using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Data;

namespace Dashboard.API.DataAccess.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<ApplicationUserOTP> _applicationUserOTPRepository;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, IRepository<ApplicationUserOTP> applicationUserOTPRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _applicationUserOTPRepository = applicationUserOTPRepository;
        }


        [HttpPost("Register")]
        //OR => [Route("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            
            var user = new ApplicationUser()
            {
                Name = registerRequest.Name,
                Email = registerRequest.Email,
                UserName = registerRequest.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!result.Succeeded)
            {
                //ModelStateDictionary keyValuePairs = new ();

                //foreach (var item in result.Errors)
                //{
                //    keyValuePairs.AddModelError(string.Empty, item.Code);
                //}

                //return BadRequest(keyValuePairs);
                return BadRequest(result.Errors);
            } 

            // Send Mail Confirmation
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", token = token, user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(registerRequest.Email
                , "Falcon - Confirm Your Email!"
                , $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a></h1>");

            await _userManager.AddToRoleAsync(user!,SD.CUSTOMER_ROLE);

            return CreatedAtAction("Login", new
            {
                success_notification = "Send Email Successfully"
            });
           // return Ok(new
           //{
           //    Code = "Send Email Successfully"
           //});

        }
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "User Not Found"
                });
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid Data",
                    Description = "Invalid Or Expired Token"
                });
            else
                return Ok(new
                {
                    success_notification = "Confirm Your Email Successfully"
                });
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            

            var user = await _userManager.FindByNameAsync(loginRequest.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(loginRequest.UserNameOrEmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code= "Invalid Login",
                    Description= "Invalid User Name / Email OR Password"
                });
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                    return BadRequest(new ErrorModel
                    {
                        Code= "Too many attemps",
                        Description = "Too many attemps, try again after 5 min"
                    });

                else if (result.IsNotAllowed)
                    return BadRequest(new ErrorModel
                    {
                        Code = "Please Confirm Your Email First!!",
                        Description = "Please Confirm Your Email First!!"
                    });
                else
                    return BadRequest(new ErrorModel
                    {
                        Code = "User Not Found",
                        Description = "Invalid User Name / Email OR Password"
                    });

                
            }
            return Ok(new
            {
                success_notification= "Login Successfully"
            });
        }
        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest resendEmailConfirmationRequest)
        {
            

            var user = await _userManager.FindByNameAsync(resendEmailConfirmationRequest.UserNameOREmail) ?? await _userManager.FindByEmailAsync(resendEmailConfirmationRequest.UserNameOREmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "Invalid Login",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            if (user.EmailConfirmed)
            {
                
                return NotFound(new ErrorModel
                {
                    Code = "Already Confirmed!!!",
                    Description= "Already Confirmed!!!"
                });
            }

            // Send Mail Confirmation
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = Url.Action(nameof(ConfirmEmail), "Account", new { area = "Identity", token = token, user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email!
                , "Ecommerce 518 - Resend Confirm Your Email!"
                , $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a></h1>");

            return Created("Index", new
            {
                success_notification = "Send Email Successfully"
            });
        }
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest, CancellationToken cancellationToken)
        {
            

            var user = await _userManager.FindByNameAsync(forgetPasswordRequest.UserNameOREmail) ?? await _userManager.FindByEmailAsync(forgetPasswordRequest.UserNameOREmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "Invalid Login",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            var otp = new Random().Next(1000, 9999).ToString();

            var userOTPs = await _applicationUserOTPRepository.GetAsync(e => e.ApplicationUserId == user.Id);

            var totalCount = userOTPs.Count(e => (DateTime.UtcNow - e.CreateAt).TotalHours < 24);

            if (totalCount > 5)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Too many attempts",
                    Description = "Too many attempts, try again after 5 min"
                });
            }
            else
            {
                await _applicationUserOTPRepository.CreateAsync(new()
                {
                    ApplicationUserId = user.Id,
                    CreateAt = DateTime.UtcNow,
                    IsValid = true,
                    Id = Guid.NewGuid().ToString(),
                    OTP = otp,
                    ValidTo = DateTime.UtcNow.AddMinutes(30)
                }, cancellationToken: cancellationToken);
                await _applicationUserOTPRepository.CommitAsync(cancellationToken);

                await _emailSender.SendEmailAsync(user.Email!
                    , "Ecommerce 518 - Forget Password!"
                    , $"<h1>Use this OTP: {otp} To Validate Your Account. Don't share it.</h1>");

            }

            return CreatedAtAction("ValidateOTP", new { userId = user.Id }, new
            {
                success_notification = "Send OTP Your Email"
            });
        }
        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(ValidateOTPRequest validateOTPRequest)
        {
           

            var validOTP = await _applicationUserOTPRepository.GetOneAsync(e => e.ApplicationUserId == validateOTPRequest.UserId && e.IsValid && e.ValidTo > DateTime.UtcNow);

            if (validOTP is null)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid OTP",
                    Description = "Invalid OTP"
                });
            }

            return CreatedAtAction(nameof(NewPassword), new { userId = validateOTPRequest.UserId}, new
            {
                success_notification = "Valid OTP "
            });
        }
        [HttpPost("NewPassword")]
        public async Task<IActionResult> NewPassword(NewPasswordRequest newPasswordRequest)
        {
            
            var user = await _userManager.FindByIdAsync(newPasswordRequest.UserId);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _userManager.ResetPasswordAsync(user, token, newPasswordRequest.Password);

            return CreatedAtAction("Login", new
            {
                success_notification = "Change Password Successfully"
            });
        }
    }
}

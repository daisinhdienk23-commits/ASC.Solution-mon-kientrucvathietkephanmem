using ASC.Utilities;
using ASC.Web.Areas.Accounts.Models;
using ASC.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASC.Web.Areas.Accounts.Controllers
{
    [Area("Accounts")]
    [Authorize(Roles = "Admin")]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IEmailSender _emailSender;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        [HttpGet]
        public IActionResult ServiceEngineers()
        {
            var serviceEngineers = _userManager.GetUsersInRoleAsync("Engineer").Result;

            var model = new ServiceEngineerViewModel
            {
                ServiceEngineers = serviceEngineers.ToList(),
                Registration = new ServiceEngineerRegistrationViewModel()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ServiceEngineers(ServiceEngineerViewModel model)
        {
            if (model.Registration == null)
            {
                return RedirectToAction("ServiceEngineers");
            }

            if (model.Registration.IsEdit == false)
            {
                var user = new IdentityUser
                {
                    UserName = model.Registration.Email,
                    Email = model.Registration.Email,
                    EmailConfirmed = true,
                    LockoutEnabled = true
                };

                var result = await _userManager.CreateAsync(user, model.Registration.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Engineer");
                }
            }
            else
            {
                var user = await _userManager.FindByEmailAsync(model.Registration.Email);

                if (user != null)
                {
                    user.UserName = model.Registration.UserName;
                    user.Email = model.Registration.Email;

                    if (model.Registration.IsActive)
                    {
                        user.LockoutEnd = null;
                    }
                    else
                    {
                        user.LockoutEnd = DateTimeOffset.MaxValue;
                    }

                    await _userManager.UpdateAsync(user);
                }
            }

            return RedirectToAction("ServiceEngineers");
        }

        [HttpGet]
        public IActionResult Customers()
        {
            var customers = _userManager.GetUsersInRoleAsync("Customer").Result;

            var model = new CustomerViewModel
            {
                Customers = customers.ToList(),
                Registration = new CustomerRegistrationViewModel()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Customers(CustomerViewModel model)
        {
            if (model.Registration == null)
            {
                return RedirectToAction("Customers");
            }

            var user = await _userManager.FindByEmailAsync(model.Registration.Email);

            if (user != null)
            {
                user.UserName = model.Registration.UserName;
                user.Email = model.Registration.Email;

                if (model.Registration.IsActive)
                {
                    user.LockoutEnd = null;
                }
                else
                {
                    user.LockoutEnd = DateTimeOffset.MaxValue;
                }

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    string status = model.Registration.IsActive ? "Active" : "Deactive";

                    await _emailSender.SendEmailAsync(
                        user.Email,
                        "Account Status Updated",
                        $"Your account has been changed to {status}."
                    );

                    TempData["SuccessMessage"] = "Cập nhật trạng thái khách hàng thành công.";
                }
            }

            return RedirectToAction("Customers");
        }
        [HttpGet]
        public IActionResult Profile()
        {
            var user = HttpContext.User.GetCurrentUserDetails();

            return View(new ProfileModel() { UserName = user.Name });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileModel profile)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Update UserName
            var user = await _userManager.FindByEmailAsync(HttpContext.User.GetCurrentUserDetails().Email);

            user.UserName = profile.UserName;

            IdentityResult result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                result.Errors.ToList().ForEach(p => ModelState.AddModelError("", p.Description));
                return View();
            }

            await _signInManager.RefreshSignInAsync(user);

            return RedirectToAction("Dashboard", "Dashboard", new { area = "ServiceRequests" });
        }
    }
}
using DigitalSign.Web.Models;
using DigitalSign.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigitalSign.Web.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApiService _api;

        public SettingsController(ApiService api)
        {
            _api = api;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Profile()
        {
            try
            {
                var token = HttpContext.Session.GetString("token");

                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Account");

                var profile = await _api.GetWithAuthAsync<ProfileDto>(
                    "/api/users/profile", token);

                return View(profile);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var token = HttpContext.Session.GetString("token");

                var dto = new
                {
                    model.CurrentPassword,
                    model.NewPassword,
                    model.ConfirmPassword
                };

                var response = await _api.PostWithAuthAsync<string>(
                    "/api/users/change-password", dto, token);

                TempData["Success"] = "Password changed successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(model); // stay on same page
            }
        }
    }
}
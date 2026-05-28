using DigitalSign.Web.Models;
using DigitalSign.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace DigitalSign.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _api;

        public AccountController(ApiService api)
        {
            _api = api;
        }

        // ================= REGISTER =================

        [HttpGet]
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Step = 2;
                return View(model);
            }

            try
            {
                await _api.PostAsync<object>("/api/auth/register", model);

                TempData["RegistrationSuccess"] = true;
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            { 

                ModelState.AddModelError("", ex.Message);

                ViewBag.Step = 2; 
                return View(model);
            }
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            if (TempData.ContainsKey("RegistrationSuccess"))
            {
                TempData.Remove("RegistrationSuccess"); // ⭐ force remove
                TempData["Success"] = "Registration successful. Please login.";
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var response = await _api.PostAsync<LoginResponseViewModel>(
                    "/api/auth/login", model);

                HttpContext.Session.SetString("token", response.Token);
                HttpContext.Session.SetString("role", response.Role);

                return RedirectToAction("Index", "Dashboard");
            }
            catch
            {
                TempData["Error"] = "Invalid email or password.";
                return RedirectToAction("Login");
            }
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
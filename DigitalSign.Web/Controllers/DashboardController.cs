using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using DigitalSign.Web.Models;
using DigitalSign.Web.Services;

namespace DigitalSign.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApiService _api;

        public DashboardController(ApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            // protect dashboard
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Role = HttpContext.Session.GetString("role");

            // 🔥 ADD THIS PART ONLY
            var token = HttpContext.Session.GetString("token");

            var documents = await _api.GetWithAuthAsync<List<DocumentDto>>(
                "/api/documents", token);

            var users = await _api.GetWithAuthAsync<List<UserDto>>(
            "/api/users", token);
            ViewBag.Signers = users.Where(u => u.Role == "Signer").ToList();

            return View(documents); 
            // 🔥 pass model
        }
    }
}
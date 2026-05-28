using DigitalSign.Web.Models;
using DigitalSign.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
namespace DigitalSign.Web.Controllers
{
    public class DocumentController : Controller
    {
        private readonly ApiService _api;

        public DocumentController(ApiService api)
        {
            _api = api;
        }

        // ================= UPLOAD PAGE =================

        [HttpGet]
        public IActionResult Upload()
        {
            if (HttpContext.Session.GetString("role") != "Admin")
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(List<IFormFile> files)
        {
            if (HttpContext.Session.GetString("role") != "Admin")
                return RedirectToAction("Login", "Account");

            if (files == null || !files.Any())
            {
                TempData["Error"] = "Please select at least one file.";
                return RedirectToAction("Upload");
            }

            if (files.Count > 5)
            {
                TempData["Error"] = "Maximum 5 files allowed.";
                return RedirectToAction("Upload");
            }

            try
            {
                var token = HttpContext.Session.GetString("token");

                using var content = new MultipartFormDataContent();

                foreach (var file in files)
                {
                    var stream = file.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType =
                        new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

                    content.Add(fileContent, "Files", file.FileName);
                }

                var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await client.PostAsync(
                    "https://localhost:55096/api/documents/upload", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = error;
                    return RedirectToAction("Upload");
                }

                TempData["Success"] = "Documents uploaded successfully.";
                return RedirectToAction("Upload");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Upload");
            }
        }
        [HttpGet]
        public async Task<IActionResult> List()
        {
            if (HttpContext.Session.GetString("role") != "Admin")
                return RedirectToAction("Login", "Account");

            try
            {
                var token = HttpContext.Session.GetString("token");

                // ✅ Get documents
                var documents = await _api.GetWithAuthAsync<List<DocumentDto>>(
                    "/api/documents", token);

                // ✅ Get users
                var users = await _api.GetWithAuthAsync<List<UserDto>>(
                    "/api/users", token);

                // ✅ Filter only signers
                ViewBag.Signers = users.Where(u => u.Role == "Signer").ToList();

                return View(documents);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> Pending()
        {
            if (HttpContext.Session.GetString("role") != "Signer")
                return RedirectToAction("Login", "Account");

            try
            {
                var token = HttpContext.Session.GetString("token");

                var docs = await _api.GetWithAuthAsync<List<DocumentDto>>(
                    "/api/documents/my-documents", token);

                return View(docs);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AssignMultiple(List<int> selectedDocs, int signerId)
        {
            var token = HttpContext.Session.GetString("token");

            if (selectedDocs == null || !selectedDocs.Any())
            {
                TempData["Error"] = "Please select at least one document";
                return RedirectToAction("Index", "Dashboard");
            }

            try
            {
                var data = new
                {
                    DocumentIds = selectedDocs,
                    SignerId = signerId
                };

                await _api.PostWithAuthAsync<object>(
                    "/api/documents/assign-signer", data, token);

                TempData["Success"] = "Signer assigned successfully";
                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Sign(int documentId)
        {
            var token = HttpContext.Session.GetString("token");

            try
            {
                var data = new
                {
                    DocumentId = documentId
                };

                await _api.PostWithAuthAsync<object>(
                    "/api/documents/sign", data, token);

                TempData["Success"] = "Document signed successfully";
                return RedirectToAction("Pending");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Pending");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Audit(int id)
        {
            var token = HttpContext.Session.GetString("token");

            try
            {
                var audit = await _api.GetWithAuthAsync<List<AuditDto>>(
                    $"/api/documents/{id}/audit", token);

                return View(audit);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Verify(int documentId)
        {
            var token = HttpContext.Session.GetString("token");

            try
            {
                var result = await _api.PostWithAuthAsync<VerifyResultDto>(
                    "/api/documents/verify",
                    new { DocumentId = documentId },
                    token);

                if (result.IsValid)
                    TempData["Success"] = "Document is valid ✔";
                else
                    TempData["Error"] = "Document has been tampered ❌";

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Dashboard");
            }
        }
    }
}
using DigitalSign.API.Data;
using DigitalSign.API.DTOs.Documents;
using DigitalSign.API.Helpers;
using DigitalSign.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DigitalSign.API.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 📤 Upload PDF
        [Authorize(Roles = "Admin")]
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentDto dto)
        {
            try
            {
                if (dto.Files == null || !dto.Files.Any())
                    return BadRequest("At least one file is required");

                if (dto.Files.Count > 5)
                    return BadRequest("You can upload maximum 5 files at a time");

                var uploadsPath = Path.Combine(_env.ContentRootPath, "Uploads", "Documents");

                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var uploadedDocs = new List<object>();

                foreach (var file in dto.Files)
                {
                    // 🔒 File type validation
                    if (file.ContentType != "application/pdf")
                        return BadRequest($"Invalid file type: {file.FileName}");

                    // 🔒 File size limit (5MB)
                    if (file.Length > 5 * 1024 * 1024)
                        return BadRequest($"File too large: {file.FileName}");

                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var hash = HashHelper.GenerateFileHash(filePath);

                    var document = new Document
                    {
                        FileName = file.FileName,
                        FilePath = filePath,
                        Hash = hash,
                        Status = "Pending",
                        UploadedBy = userId,
                        UploadedAt = DateTime.Now
                    };

                    _context.Documents.Add(document);

                    uploadedDocs.Add(new
                    {
                        fileName = file.FileName,
                        hash = hash
                    });
                }

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Documents uploaded successfully",
                    documents = uploadedDocs
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error uploading documents",
                    error = ex.Message
                });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("assign-signer")]
        public IActionResult AssignSigner(AssignSignerDto dto)
        {
            try
            {
                if (dto.DocumentIds == null || !dto.DocumentIds.Any())
                    return BadRequest("No documents selected");

                var signer = _context.Users.Find(dto.SignerId);
                if (signer == null)
                    return NotFound("Signer not found");

                foreach (var docId in dto.DocumentIds)
                {
                    var document = _context.Documents.Find(docId);
                    if (document == null)
                        continue;

                    // 🔒 Prevent duplicate assignment
                    var exists = _context.SignerAssignments
                        .Any(x => x.DocumentId == docId && x.SignerId == dto.SignerId);

                    if (exists)
                        return BadRequest("Document already signed by the signer ");

                    var assignment = new SignerAssignment
                    {
                        DocumentId = docId,
                        SignerId = dto.SignerId,
                        Status = "Pending"
                    };

                    _context.SignerAssignments.Add(assignment);
                }

                _context.SaveChanges();

                return Ok("Signer assigned to selected documents");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error assigning signer",
                    error = ex.Message
                });
            }
        }
        [Authorize(Roles = "Signer")]
        [HttpPost("sign")]
        public IActionResult SignDocument(SignDocumentDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var assignment = _context.SignerAssignments
                    .FirstOrDefault(x => x.DocumentId == dto.DocumentId && x.SignerId == userId);

                if (assignment == null)
                    return BadRequest("You are not assigned to sign this document");

                if (assignment.Status == "Signed")
                    return BadRequest("Document already signed");

                // ✅ Step 1: Update signer
                assignment.Status = "Signed";
                assignment.SignedAt = DateTime.Now;
                assignment.SignedIp = HttpContext.Connection.RemoteIpAddress?.ToString();

                // 🔥 IMPORTANT: SAVE FIRST
                _context.SaveChanges();

                // ✅ Step 2: Now check all signers from DB
                var allSigned = _context.SignerAssignments
                    .Where(x => x.DocumentId == dto.DocumentId)
                    .All(x => x.Status == "Signed");

                if (allSigned)
                {
                    var document = _context.Documents.Find(dto.DocumentId);
                    if (document != null)
                    {
                        document.Status = "Signed";
                        _context.SaveChanges(); // 🔥 SAVE AGAIN
                    }
                }

                return Ok("Document signed successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error signing document",
                    error = ex.Message
                });
            }
        }
        [Authorize]
        [HttpPost("verify")]
        public IActionResult VerifyDocument(VerifyDocumentDto dto)
        {
            var document = _context.Documents.Find(dto.DocumentId);
            if (document == null)
                return NotFound("Document not found");

            if (!System.IO.File.Exists(document.FilePath))
                return NotFound("Stored document file missing");

            var currentHash = HashHelper.GenerateFileHash(document.FilePath);

            bool isValid = currentHash == document.Hash;

            return Ok(new
            {
                documentId = document.Id,
                isValid,
                storedHash = document.Hash,
                currentHash
            });
        }
        [Authorize]
        [HttpGet("{id}/audit")]
        public IActionResult GetAuditTrail(int id)
        {
            var auditTrail = _context.SignerAssignments
                .Where(sa => sa.DocumentId == id)
                .Join(_context.Users,
                    sa => sa.SignerId,
                    u => u.Id,
                    (sa, u) => new
                    {
                        signerName = u.Name,
                        signerEmail = u.Email,
                        status = sa.Status,
                        signedAt = sa.SignedAt,
                        signedIp = sa.SignedIp
                    })
                .ToList();

            return Ok(auditTrail);
        }
        [Authorize]
        [HttpGet]
        public IActionResult GetAllDocuments()
        {
            var documents = _context.Documents
                .Select(d => new
                {
                    d.Id,
                    d.FileName,
                    d.Status,
                    d.UploadedAt
                })
                .ToList();

            return Ok(documents);
        }
        [Authorize]
        [HttpGet("my-documents")]
        public IActionResult GetMyDocuments()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var documents = _context.SignerAssignments
                .Where(sa => sa.SignerId == userId)
                .Join(_context.Documents,
                    sa => sa.DocumentId,
                    d => d.Id,
                    (sa, d) => new
                    {
                        d.Id,
                        d.FileName,
                        sa.Status,
                        d.UploadedAt
                    })
                .ToList();

            return Ok(documents);
        }

    }
}

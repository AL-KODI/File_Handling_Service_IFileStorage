using File_Upload_Service_Project.Data;
using File_Upload_Service_Project.Models.Entities;
using File_Upload_Service_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace File_Upload_Service_Project.Controllers
{
    public class FileController: Controller
    {
        private readonly IFileStorage _fileStorage;
        private readonly ApplicationDbContext _db;

        public FileController(IFileStorage fileStorage, ApplicationDbContext db)
        {
            _fileStorage = fileStorage;
            _db = db;
        }

        [HttpGet]
        public IActionResult FileUpload()
        {
           var files = _db.FileUploads.ToList();

            //Pass to View via ViewBag
           ViewBag.FilesList = files;
           return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FileUpload(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                ModelState.AddModelError("", "Please select one or more files.");
                var _files = _db.FileUploads.ToList();

                //Pass to View via ViewBag
                ViewBag.FilesList = _files;
                return View();
            }

            var uploadedCount = 0;
            foreach (var file in files)
            {
                try
                {
                    if (file.Length == 0) continue;

                    // Optional: limit file size (e.g. 50MB max)
                    const long fileLimit = 50 * 1024 * 1024;
                    if (file.Length > fileLimit)
                    {
                        ModelState.AddModelError("", $"File '{file.FileName}' exceeds the maximum allowed size.");
                        continue;
                    }

                    // Save file to local storage
                    string relativePath = await _fileStorage.SaveFileAsync(file);
                    var TID = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    // Record metadata in database
                    var record = new FileUpload
                    {
                        FileName = Path.GetFileName(file.FileName),
                        FilePath = relativePath,
                        Type = file.ContentType,
                        Size = file.Length,
                        UploadedOn = DateTime.UtcNow,
                        
                    };
                    _db.FileUploads.Add(record);
                    uploadedCount++;
                }
                catch (Exception ex)
                {
                    // Log exception (omitted) and inform user
                    ModelState.AddModelError("", $"Error uploading '{file.FileName}': {ex.Message}");
                }
            }

            await _db.SaveChangesAsync();
            ViewData["Result"] = $"{uploadedCount} file(s) uploaded successfully.";
           var uploaded_files = _db.FileUploads.ToList();

            //Pass to View via ViewBag
            ViewBag.FilesList = uploaded_files;
            return View();
            
        }
    
    }
}

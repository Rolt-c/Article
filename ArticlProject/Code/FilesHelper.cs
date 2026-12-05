using System.Text;
using System.Text.RegularExpressions;

namespace ArticlProject.Code
{
    /// <summary>Validates and stores uploaded images in wwwroot/Images.</summary>
    public class FilesHelper
    {
        public const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment webHost;

        public FilesHelper(IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
        }

        /// <summary>Returns an Arabic error message, or null when the file is acceptable.</summary>
        public string? Validate(IFormFile? file, bool required)
        {
            if (file == null || file.Length == 0)
            {
                return required ? "الرجاء اختيار صورة." : null;
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return "حجم الصورة كبير جداً. الحد الأقصى هو 2 ميغابايت.";
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "نوع الملف غير مسموح. الأنواع المسموحة: jpg, jpeg, png, webp.";
            }

            return null;
        }

        /// <summary>Saves the file and returns the stored file name (empty when there is no file).</summary>
        public string UploadFile(IFormFile? file, string folder = "Images")
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            var directory = GetDirectory(folder);
            Directory.CreateDirectory(directory); // create the folder if the host does not have it yet

            var fileName = Guid.NewGuid() + "-" + Sanitize(file.FileName);
            var filePath = Path.Combine(directory, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return fileName;
        }

        /// <summary>Deletes a stored file if it exists. Only the file name is used, never a path.</summary>
        public void DeleteFile(string? fileName, string folder = "Images")
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            var filePath = Path.Combine(GetDirectory(folder), Path.GetFileName(fileName));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        private string GetDirectory(string folder)
        {
            var root = webHost.WebRootPath ?? Path.Combine(webHost.ContentRootPath, "wwwroot");
            return Path.Combine(root, folder);
        }

        // Strips any path and keeps only URL-safe characters; the extension is preserved.
        private static string Sanitize(string originalName)
        {
            var name = Path.GetFileName(originalName);
            var extension = Path.GetExtension(name).ToLowerInvariant();
            var baseName = Path.GetFileNameWithoutExtension(name);

            baseName = Regex.Replace(baseName, @"[^A-Za-z0-9_-]", "_");
            if (baseName.Length > 60)
            {
                baseName = baseName.Substring(0, 60);
            }
            if (string.IsNullOrWhiteSpace(baseName))
            {
                baseName = "image";
            }

            return baseName + extension;
        }
    }
}

using MVCDemo03.Services.Interfaces;
using System.Net.Mime;

namespace MVCDemo03.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        //Max allowed size --> 5MB [5*1024*1024]
        private const long MaxFileSize = 5 * 1024 * 1024;

        //Allowed Extensions
        private static readonly string[] AllowedExtensions = [".jpg", ".png", ".jpeg"];
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger , IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            if(string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var folderPath = Path.Combine(_env.ContentRootPath, folderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if(!File.Exists(fullPath)) return false;

                File.Delete(fullPath);

                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete the file : {fileName}");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var folderPath = Path.Combine(_env.ContentRootPath, folderName);
            var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var extension = Path.GetExtension(fullPath).ToLowerInvariant();

            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet_stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

                return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null!;

            if (fileStream.Length == 0) return null!;

            if(fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Reject upload ---> file too large : {fileStream.Length} bytes");
                return null!;
            }
            // validate extension
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Reject upload ---> file extension not allowed : {extension}");
                return null!;
            }

            //prepare the upload folder
            var uploadsFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);

            //Generate unique fileName
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            //Generate fullPath [folderPath + fileName]
            var filePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

                await fileStream.CopyToAsync(fs , ct);

                return storedFileName;
            }
            catch (Exception)
            {
                _logger.LogError($"Failed to upload the file {fileName}");
                return null!;
            }
        }
    }
}

using GymMangment.BLL.Common;
using GymMangment.BLL.Services.interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymMangment.BLL.Services.Classes
{
    public class AttatchmentService : IAttatchmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly ILogger<AttatchmentService> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AttatchmentService(ILogger<AttatchmentService> logger, IWebHostEnvironment web)
        {
            _logger = logger;
            _webHostEnvironment = web;
        }

        public async Task<Result<string>> UploadAsync(Stream fileStream, string fileName, string folderPath, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead || fileStream.Length == 0)
                return Result<string>.ValidationError("Profile photo is required.");

            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Invalid file extension. Allowed extensions are: {AllowedExtensions}", string.Join(", ", AllowedExtensions));
                return Result<string>.ValidationError("Invalid file type. Only .jpg, .jpeg, and .png files are allowed.");
            }

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("File size exceeds the maximum limit of {MaxFileSize} bytes.", MaxFileSize);
                return Result<string>.ValidationError("File size must not exceed 5 MB.");
            }

            var uploadsFolder = GetStorageFolder(folderPath);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return Result<string>.Ok(uniqueFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while uploading the file.");
                return Result<string>.Fail("An error occurred while saving the uploaded photo.");
            }
        }

        public async Task<(byte[] FileBytes, string ContentType)?> GetFileAsync(string fileName, string folderName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            var safeFileName = Path.GetFileName(fileName);
            var filePath = Path.Combine(GetStorageFolder(folderName), safeFileName);
            if (!File.Exists(filePath))
                return null;

            var contentType = Path.GetExtension(safeFileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var bytes = await File.ReadAllBytesAsync(filePath, ct);
            return (bytes, contentType);
        }

        public bool delete(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return false;

            try
            {
                var safeFileName = Path.GetFileName(fileName);
                var filePath = Path.Combine(GetStorageFolder(folderName), safeFileName);
                if (!File.Exists(filePath)) return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the file {FileName}.", fileName);
                return false;
            }
        }

        private string GetStorageFolder(string folderName)
            => Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads", folderName);
    }
}

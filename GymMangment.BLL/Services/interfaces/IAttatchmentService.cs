using GymMangment.BLL.Common;

namespace GymMangment.BLL.Services.interfaces
{
    public interface IAttatchmentService
    {
        Task<Result<string>> UploadAsync(Stream fileStream, string fileName, string folderPath, CancellationToken ct = default);
        Task<(byte[] FileBytes, string ContentType)?> GetFileAsync(string fileName, string folderName, CancellationToken ct = default);
        bool delete(string fileName, string folderName);
    }
}

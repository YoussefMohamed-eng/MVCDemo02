using System.Net.Mime;

namespace MVCDemo03.Services.Interfaces
{
    public interface IAttachmentService
    {
        //Upload
        Task<string?> UploadAsync(Stream fileStream,string fileName,string folderName , CancellationToken ct =default);
        //Delete
        bool Delete(string fileName, string folderName);
        // GetFile
        (Stream stream, string contentType)? GetFile(string fileName, string folderName);

    }
}

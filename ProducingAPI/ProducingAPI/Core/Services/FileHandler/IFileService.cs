using ProducingAPI.Core.Domain.Entities.Global;

namespace ProducingAPI.Core.Services.FileHandler
{
    public interface IFileService
    {
        AppFile GetFileMetadata(Guid fileId);

        Task<AppFile> UploadFile(IFormFile file, string type, string identifier, int? documentId = null);

        Task<AppFile> UploadFileBytes(byte[] bytes,
            string fileName,
            string contentType,
            string type,
            string userId,
            int? documentId = null);

        Task<AppFile> EditFile(Guid fileId, IFormFile newFile, string type, string identifier, int? documentId = null);

        Task DeleteFile(Guid fileId);
        Task<FileStream> DownloadFile(Guid fileId);

        Task<List<AppFile>> GetFilesByDocumentIdAsync(int documentId);
        Task<List<AppFile>> GetFilesByUserIdAsync(string userId);

        Task<AppFile> GetUserAvatarFileAsync(string userId);

        string GenerateFileUrl(string filePath);
        Task<string> ConvertFileToBase64(Guid fileId);

        Task AssignDocumentAsync(Guid fileId, int documentId);
        Task UnassignDocumentAsync(Guid fileId);
    }
    //Task<AppFile> UploadFileV1(IFormFile file);
    //Task<AppFile> EditFileV1(Guid fileId, IFormFile newFile);

    //public interface IFileService
    //{
    //    AppFile GetFileMetadata(Guid fileId);
    //    Task<AppFile> UploadFile(IFormFile file);
    //    Task<FileStream> DownloadFile(Guid fileId);
    //    Task<AppFile> EditFile(Guid fileId, IFormFile newFile);
    //    Task DeleteFile(Guid fileId);
    //}
}

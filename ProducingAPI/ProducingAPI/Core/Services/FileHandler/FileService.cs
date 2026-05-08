using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Infrastructure.Database;

namespace ProducingAPI.Core.Services.FileHandler
{
    public class FileService(string baseStoragePath, ApplicationDbContext context) : IFileService
    {
        //private readonly FileStorageOptions _options;
        private readonly ApplicationDbContext _context = context;

        private readonly string _baseStoragePath = baseStoragePath;

        private readonly string[] _allowedContentTypes =
        [
            "image/jpeg",
            "image/png",
            "application/pdf",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", // DOCX
            "application/msword", // DOC
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // XLSX
            "application/vnd.ms-excel", // XLS
            "application/vnd.openxmlformats-officedocument.presentationml.presentation", // PPTX
            "application/vnd.ms-powerpoint", // PPT
            "text/csv"
        ];

        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        public AppFile GetFileMetadata(Guid fileId)
        {
            var appFile = _context.AppFiles.Find(fileId);
            return appFile ?? throw new FileNotFoundException();
        }

        //Identifier == userId
        public async Task<AppFile> UploadFile(IFormFile file, string type, string userId, int? documentId = null)
        {
            ValidateFile(file);

            // Create a structured directory path
            var targetDirectory = Path.Combine(_baseStoragePath, type, userId, DateTime.UtcNow.ToString("yyyy/MM/dd"));
            Directory.CreateDirectory(targetDirectory);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(targetDirectory, uniqueFileName).Replace("\\", "/");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var appFile = new AppFile
            {
                FileName = file.FileName,
                FilePath = filePath,
                ContentType = file.ContentType,
                Size = file.Length,
                UploadedOn = DateTime.UtcNow,
                Type = type,
                UserId = userId,
                DocumentId = documentId
            };

            _context.AppFiles.Add(appFile);
            await _context.SaveChangesAsync();

            return appFile;
        }

        public async Task<AppFile> UploadFileBytes(
            byte[] bytes,
            string fileName,
            string contentType,
            string type,
            string userId,
            int? documentId = null)
        {
            try
            {
                if (bytes == null || bytes.Length == 0)
                    throw new ArgumentException("File bytes are empty.");

                var targetDirectory = Path.Combine(_baseStoragePath, type, userId, DateTime.UtcNow.ToString("yyyy/MM/dd"));
                Directory.CreateDirectory(targetDirectory);

                var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                var filePath = Path.Combine(targetDirectory, uniqueFileName).Replace("\\", "/");

                await File.WriteAllBytesAsync(filePath, bytes);

                var appFile = new AppFile
                {
                    FileName = fileName,
                    FilePath = filePath,
                    ContentType = contentType,
                    Size = bytes.Length,
                    UploadedOn = DateTime.UtcNow,
                    Type = type,
                    UserId = userId,
                    DocumentId = documentId
                };

                _context.AppFiles.Add(appFile);
                await _context.SaveChangesAsync();

                return appFile;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public async Task<FileStream> DownloadFile(Guid fileId)
        {
            var appFile = await _context.AppFiles.FindAsync(fileId) ?? throw new FileNotFoundException("File not found.");

            return new FileStream(appFile.FilePath, FileMode.Open, FileAccess.Read);
        }

        public async Task<AppFile> EditFile(Guid fileId, IFormFile newFile, string type, string userId, int? documentId = null)
        {
            var appFile = _context.AppFiles.Find(fileId) ?? throw new FileNotFoundException("File not found.");

            if (newFile != null)
            {
                ValidateFile(newFile);

                var oldFilePath = appFile.FilePath;
                if (File.Exists(oldFilePath))
                    File.Delete(oldFilePath);

                var targetDirectory = Path.Combine(_baseStoragePath, type, userId, DateTime.UtcNow.ToString("yyyyMMdd"));
                Directory.CreateDirectory(targetDirectory);

                var uniqueFileName = $"{Guid.NewGuid()}_{newFile.FileName}";
                var filePath = Path.Combine(targetDirectory, uniqueFileName).Replace("\\", "/");

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await newFile.CopyToAsync(stream);
                }

                appFile.FileName = newFile.FileName;
                appFile.FilePath = filePath;
                appFile.ContentType = newFile.ContentType;
                appFile.Size = newFile.Length;
                appFile.UploadedOn = DateTime.UtcNow;
            }

            appFile.Type = type;
            appFile.UserId = userId;
            appFile.DocumentId = documentId ?? appFile.DocumentId;

            _context.AppFiles.Update(appFile);
            await _context.SaveChangesAsync();

            return appFile;
        }

        public async Task DeleteFile(Guid fileId)
        {
            var appFile = _context.AppFiles.Find(fileId) ?? throw new FileNotFoundException();
            var filePath = appFile.FilePath;

            // Delete the file from storage
            if (File.Exists(filePath))
                File.Delete(filePath);

            // Remove the file record from the database
            _context.AppFiles.Remove(appFile);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AppFile>> GetFilesByDocumentIdAsync(int documentId)
        {
            return await _context.AppFiles
                .AsNoTracking()
                .Where(f => f.DocumentId == documentId)
                .ToListAsync();
        }

        public async Task<List<AppFile>> GetFilesByUserIdAsync(string userId)
        {
            return await _context.AppFiles
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

        public async Task<AppFile> GetUserAvatarFileAsync(string userId)
        {
            return await _context.AppFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.UserId == userId && f.Type == "Avatar");
        }

        //Private
        // Validate file properties such as size and content type
        private void ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            //if (!_allowedContentTypes.Contains(file.ContentType))
            //    throw new ArgumentException("File type not allowed.");
            var contentType = file.ContentType ?? string.Empty;
            if (string.IsNullOrWhiteSpace(contentType) || !_allowedContentTypes.Contains(contentType))
                throw new ArgumentException("File type not allowed.");

            if (file.Length > MaxFileSize)
                throw new ArgumentException($"File size exceeds the maximum limit of {MaxFileSize / (1024 * 1024)} MB.");
        }

        // Generate a URL for accessing files
        public string GenerateFileUrl(string filePath)
        {
            return filePath.Replace("\\", "/");
        }

        // Convert a file path to Base64
        public async Task<string> ConvertFileToBase64(Guid fileId)
        {
            var appFile = await _context.AppFiles.FindAsync(fileId) ?? throw new FileNotFoundException("File not found.");
            var filePath = appFile.FilePath;

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found on disk.");

            var fileBytes = await File.ReadAllBytesAsync(filePath);
            return Convert.ToBase64String(fileBytes);
        }

        public async Task AssignDocumentAsync(Guid fileId, int documentId)
        {
            var affected = await _context.AppFiles
                .Where(f => f.FileId == fileId)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(f => f.DocumentId, documentId));

            if (affected == 0)
                throw new FileNotFoundException($"File {fileId} not found.");
        }

        public async Task UnassignDocumentAsync(Guid fileId)
        {
            var affected = await _context.AppFiles
                .Where(f => f.FileId == fileId)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(f => f.DocumentId, (int?)null));

            if (affected == 0)
                throw new FileNotFoundException($"File {fileId} not found.");
        }
    }
}
//V1
//public async Task<AppFile> UploadFileV1(IFormFile file)
//{
//    // Validate file
//    if (file.Length == 0)
//        throw new ArgumentException("File is empty");

//    //var allowedContentTypes = new[] { "image/jpeg", "image/png", "application/pdf" };
//    //if (!allowedContentTypes.Contains(file.ContentType))
//    //{
//    //    throw new ArgumentException("File type is not allowed");
//    //}

//    var filePath = Path.Combine(this._baseStoragePath, file.FileName);
//    using (var stream = new FileStream(filePath, FileMode.Create))
//    {
//        await file.CopyToAsync(stream);
//    }

//    var appFile = new AppFile
//    {
//        FileName = file.FileName,
//        FilePath = filePath.Replace("\\", "/"),
//        ContentType = file.ContentType,
//        Size = file.Length,
//        UploadedOn = DateTime.UtcNow
//    };

//    _context.AppFiles.Add(appFile);
//    await _context.SaveChangesAsync();

//    return appFile;
//}

//public async Task<AppFile> EditFileV1(Guid fileId, IFormFile newFile)
//{
//    var appFile = _context.AppFiles.Find(fileId) ?? throw new FileNotFoundException();

//    // Delete old file
//    var oldFilePath = appFile.FilePath.Replace("/", "\\");

//    if (File.Exists(oldFilePath))
//        File.Delete(oldFilePath);

//    // Save new file
//    var filePath = Path.Combine(this._baseStoragePath, newFile.FileName);
//    using (var stream = new FileStream(filePath, FileMode.Create))
//    {
//        await newFile.CopyToAsync(stream);
//    }

//    var normalizedFilePath = filePath.Replace("\\", "/");

//    // Update file metadata
//    appFile.FileName = newFile.FileName;
//    appFile.FilePath = normalizedFilePath;
//    appFile.ContentType = newFile.ContentType;
//    appFile.Size = newFile.Length;
//    appFile.UploadedOn = DateTime.UtcNow;

//    _context.AppFiles.Update(appFile);
//    await _context.SaveChangesAsync();

//    return appFile;
//}

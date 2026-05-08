namespace ProducingAPI.Core.Domain.DTOs.Files
{
    public class UploadedFile
    {
        public string Name { get; set; }
        public long Size { get; set; }
        public string Type { get; set; }
        public long LastModified { get; set; }
        public string Base64 { get; set; }
    }
}

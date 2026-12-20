using GymSystem_backend.Services.Interfaces;

namespace GymSystem_backend.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }
        private const long MaxFileSize = 5 * 1024 * 1024; 
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment env;

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if(fileStream.Length == 0) return null;

            if(fileStream.Length > MaxFileSize) return null; // Limit file size to 5MB

            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) || !AllowedExtensions.Contains(Extension)) return null;

            var uploadFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadFolderPath); 

            var stroredFileName = $"{Guid.NewGuid()}{Extension}";
            var fileFullPath = Path.Combine(uploadFolderPath, stroredFileName);

            try
            {
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);

                return stroredFileName;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return null;
            }

        }
        private string GetFolderPath(string folderName)
        {
           return Path.Combine(env.ContentRootPath,folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine( ex.Message);
                return false;
               
            }
        }

        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;
            var ContentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"

            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, ContentType);




        }
    }
}

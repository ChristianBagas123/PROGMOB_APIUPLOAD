
namespace OnlineTraining.Api.PublicClasses
{
    public class UploadHandler
    {
        public async Task<string> UploadAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName).ToLower();
            var validExtensions = new List<string> { ".jpeg", ".jpg", ".png", ".gif", ".webp" };

            if (!validExtensions.Contains(extension))
            {
                return $"Ekstensi file tidak valid. Hanya diperbolehkan: {string.Join(", ", validExtensions)}";
            }

            long size = file.Length;
            long maxSize = 20 * 1024 * 1024; // 20 MB

            if (size > maxSize)
            {
                return "Ukuran file terlalu besar! Maksimum 20MB.";
            }

            string fileName = $"{Guid.NewGuid()}{extension}";
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await file.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                return $"Gagal menyimpan file: {ex.Message}";
            }

            return fileName;
        }
    }
}

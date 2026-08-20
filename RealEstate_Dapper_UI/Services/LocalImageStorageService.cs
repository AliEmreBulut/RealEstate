namespace RealEstate_Dapper_UI.Services
{
    public class LocalImageStorageService : IImageStorageService
    {
        public const long MaxFileSizeInBytes = 10 * 1024 * 1024;

        private static readonly string[] UploadDirectorySegments = { "uploads", "properties" };

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp"
        };

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<LocalImageStorageService> _logger;

        public LocalImageStorageService(IWebHostEnvironment environment, ILogger<LocalImageStorageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> SaveAsync(IFormFile? file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0) return null;

            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Gorsel reddedildi: izin verilmeyen uzanti. Uzanti: {Extension}", extension);
                return null;
            }

            if (file.Length > MaxFileSizeInBytes)
            {
                _logger.LogWarning("Gorsel reddedildi: boyut sinirin uzerinde. Boyut: {Length} bayt", file.Length);
                return null;
            }

            var uploadDirectory = Path.Combine(
                new[] { _environment.WebRootPath }.Concat(UploadDirectorySegments).ToArray());
            Directory.CreateDirectory(uploadDirectory);

            var uniqueName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadDirectory, uniqueName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            return "/" + string.Join('/', UploadDirectorySegments) + "/" + uniqueName;
        }

        public async Task<List<string>> SaveManyAsync(IEnumerable<IFormFile>? files, CancellationToken cancellationToken = default)
        {
            var savedPaths = new List<string>();
            if (files == null) return savedPaths;

            foreach (var file in files)
            {
                var savedPath = await SaveAsync(file, cancellationToken);
                if (savedPath != null) savedPaths.Add(savedPath);
            }

            return savedPaths;
        }
    }
}

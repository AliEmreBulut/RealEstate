using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class LocalImageStorageServiceTests : IDisposable
{
    private readonly string _webRoot;
    private readonly LocalImageStorageService _storage;

    public LocalImageStorageServiceTests()
    {
        _webRoot = Path.Combine(Path.GetTempPath(), "realestate-image-storage-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_webRoot);
        _storage = new LocalImageStorageService(
            new FakeWebHostEnvironment(_webRoot),
            NullLogger<LocalImageStorageService>.Instance);
    }

    [Fact]
    public async Task SaveAsync_WritesFileUnderUploadsAndReturnsRelativePath()
    {
        var savedPath = await _storage.SaveAsync(CreateFile("photo.PNG", 128));

        Assert.NotNull(savedPath);
        Assert.StartsWith("/uploads/properties/", savedPath);
        Assert.EndsWith(".PNG", savedPath);
        Assert.True(Guid.TryParse(Path.GetFileNameWithoutExtension(savedPath), out _));

        var absolutePath = Path.Combine(_webRoot, savedPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(absolutePath));
        Assert.Equal(128, new FileInfo(absolutePath).Length);
    }

    [Fact]
    public async Task SaveAsync_ReturnsNullForDisallowedExtension()
    {
        Assert.Null(await _storage.SaveAsync(CreateFile("payload.exe", 16)));
        Assert.Null(await _storage.SaveAsync(CreateFile("no-extension", 16)));
        Assert.Empty(EnumerateUploads());
    }

    [Fact]
    public async Task SaveAsync_ReturnsNullWhenFileExceedsSizeLimit()
    {
        Assert.Null(await _storage.SaveAsync(CreateFile("huge.jpg", LocalImageStorageService.MaxFileSizeInBytes + 1)));
        Assert.Empty(EnumerateUploads());
    }

    [Fact]
    public async Task SaveAsync_ReturnsNullForNullOrEmptyFile()
    {
        Assert.Null(await _storage.SaveAsync(null));
        Assert.Null(await _storage.SaveAsync(CreateFile("empty.jpg", 0)));
        Assert.Empty(EnumerateUploads());
    }

    [Fact]
    public async Task SaveManyAsync_KeepsValidFilesAndSkipsRejectedOnes()
    {
        var savedPaths = await _storage.SaveManyAsync(new[]
        {
            CreateFile("first.jpg", 32),
            CreateFile("script.js", 32),
            CreateFile("second.webp", 32)
        });

        Assert.Equal(2, savedPaths.Count);
        Assert.EndsWith(".jpg", savedPaths[0]);
        Assert.EndsWith(".webp", savedPaths[1]);
        Assert.Equal(2, EnumerateUploads().Count());
    }

    [Fact]
    public async Task SaveManyAsync_ReturnsEmptyListForNullCollection()
    {
        Assert.Empty(await _storage.SaveManyAsync(null));
    }

    private IEnumerable<string> EnumerateUploads()
    {
        var uploadDirectory = Path.Combine(_webRoot, "uploads", "properties");
        return Directory.Exists(uploadDirectory)
            ? Directory.EnumerateFiles(uploadDirectory)
            : Enumerable.Empty<string>();
    }

    private static IFormFile CreateFile(string fileName, long length)
    {
        var content = new MemoryStream(new byte[length]);
        return new FormFile(content, 0, length, "file", fileName);
    }

    public void Dispose()
    {
        if (Directory.Exists(_webRoot)) Directory.Delete(_webRoot, recursive: true);
    }

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public FakeWebHostEnvironment(string webRootPath)
        {
            WebRootPath = webRootPath;
            ContentRootPath = webRootPath;
            WebRootFileProvider = new NullFileProvider();
            ContentRootFileProvider = new NullFileProvider();
        }

        public string WebRootPath { get; set; }
        public IFileProvider WebRootFileProvider { get; set; }
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; }
        public IFileProvider ContentRootFileProvider { get; set; }
        public string EnvironmentName { get; set; } = "Test";
    }
}

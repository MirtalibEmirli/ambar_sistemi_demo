using Application.Common.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;

namespace Infrastructure.Services;

/// <summary>
/// Stores files on the local disk under the web root (wwwroot).
/// </summary>
public class FileStorageService : IFileStorageService
{
    private readonly string _webRoot;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;

        Directory.CreateDirectory(_webRoot);
    }

    public async Task<string> WriteAsync(string relativePath, byte[] bytes, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_webRoot, NormalizeRelative(relativePath));
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);
        return relativePath;
    }

    public async Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_webRoot, NormalizeRelative(relativePath));
        return File.Exists(fullPath)
            ? await File.ReadAllBytesAsync(fullPath, cancellationToken)
            : null;
    }

    public Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_webRoot, NormalizeRelative(relativePath));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public bool Exists(string relativePath)
        => File.Exists(Path.Combine(_webRoot, NormalizeRelative(relativePath)));

    private static string NormalizeRelative(string relativePath)
        => relativePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
}

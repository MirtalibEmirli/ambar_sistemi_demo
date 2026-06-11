using Application.Common.Interfaces.Services;

namespace Infrastructure.Services;

/// <summary>
/// High-level file operations: generates a unique name, delegates storage to
/// <see cref="IFileStorageService"/>, and returns a public-facing URL.
/// </summary>
public class FileService : IFileService
{
    private readonly IFileStorageService _storage;

    public FileService(IFileStorageService storage) => _storage = storage;

    public async Task<StoredFile> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken cancellationToken = default)
    {
        using var memory = new MemoryStream();
        await content.CopyToAsync(memory, cancellationToken);
        return await SaveBytesAsync(memory.ToArray(), originalFileName, folder, cancellationToken);
    }

    public Task<StoredFile> SaveBase64Async(string base64Content, string originalFileName, string folder, CancellationToken cancellationToken = default)
    {
        var commaIndex = base64Content.IndexOf(',');
        if (commaIndex >= 0)
            base64Content = base64Content[(commaIndex + 1)..];

        var bytes = Convert.FromBase64String(base64Content);
        return SaveBytesAsync(bytes, originalFileName, folder, cancellationToken);
    }

    public Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
        => _storage.DeleteAsync(relativePath, cancellationToken);

    private async Task<StoredFile> SaveBytesAsync(byte[] bytes, string originalFileName, string folder, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(originalFileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var relativePath = $"uploads/{folder.Trim('/')}/{fileName}";

        await _storage.WriteAsync(relativePath, bytes, cancellationToken);

        var url = "/" + relativePath;
        var contentType = GetContentType(extension);

        return new StoredFile(fileName, relativePath, url, bytes.Length, contentType);
    }

    private static string GetContentType(string extension) => extension.ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".pdf" => "application/pdf",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".csv" => "text/csv",
        _ => "application/octet-stream"
    };
}

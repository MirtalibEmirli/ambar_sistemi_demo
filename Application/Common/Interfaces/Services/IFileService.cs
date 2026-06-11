namespace Application.Common.Interfaces.Services;

/// <summary>
/// Abstraction over a saved file's metadata returned by the storage service.
/// </summary>
public record StoredFile(string FileName, string RelativePath, string Url, long SizeBytes, string ContentType);

/// <summary>
/// High-level file operations (validation, naming) used by handlers.
/// </summary>
public interface IFileService
{
    Task<StoredFile> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken cancellationToken = default);
    Task<StoredFile> SaveBase64Async(string base64Content, string originalFileName, string folder, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}

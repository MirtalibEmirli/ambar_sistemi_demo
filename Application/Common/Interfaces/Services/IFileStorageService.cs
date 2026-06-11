namespace Application.Common.Interfaces.Services;

/// <summary>
/// Low-level byte storage abstraction (local disk under wwwroot today; could be
/// swapped for blob/object storage without touching handlers).
/// </summary>
public interface IFileStorageService
{
    Task<string> WriteAsync(string relativePath, byte[] bytes, CancellationToken cancellationToken = default);
    Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
    bool Exists(string relativePath);
}

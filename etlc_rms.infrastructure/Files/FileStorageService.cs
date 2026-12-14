using System.Security.Cryptography;

namespace etlc_rms.infrastructure.Files;

public interface IFileStorageService
{
    Task<StoredFileResult> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
    Task<byte[]> ReadAsync(string storagePath, CancellationToken cancellationToken = default);
}

public sealed record StoredFileResult(string StoragePath, long FileSizeBytes, string Sha256Hash);

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService()
    {
        _rootPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "ETLC_RMS",
            "Attachments");
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredFileResult> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(fileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".bin";
        var safeSubDir = DateTime.UtcNow.ToString("yyyy-MM");
        var folder = Path.Combine(_rootPath, safeSubDir);
        Directory.CreateDirectory(folder);

        var uniqueName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, uniqueName);
        var relativePath = Path.Combine(safeSubDir, uniqueName);

        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, cancellationToken);
        var bytes = ms.ToArray();

        await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);

        var hashBytes = SHA256.HashData(bytes);
        var sha256 = Convert.ToHexString(hashBytes).ToLowerInvariant();

        return new StoredFileResult(relativePath, bytes.LongLength, sha256);
    }

    public async Task<byte[]> ReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, storagePath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Attachment file not found on disk.", storagePath);
        }
        return await File.ReadAllBytesAsync(fullPath, cancellationToken);
    }
}

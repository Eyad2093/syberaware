namespace IBT.Application.Common.Interfaces
{

    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string category, CancellationToken cancellationToken = default);
        Task<Stream?> GetFileAsync(string filePath, CancellationToken cancellationToken = default);
        Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);
        Task<string> ComputeHashAsync(Stream fileStream, CancellationToken cancellationToken = default);
    }
}

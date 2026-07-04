
namespace QuickBite.Infrastructure.Files;

public interface IFileService
{
    Task<Result<string>> SaveImageAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task<Result> DeleteImageAsync(string imagePath, CancellationToken cancellationToken = default);
}


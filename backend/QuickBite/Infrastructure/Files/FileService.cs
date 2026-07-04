namespace QuickBite.Infrastructure.Files;

public class FileService(IWebHostEnvironment env) : IFileService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    public async Task<Result<string>> SaveImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length > MaxFileSize)
            return Result.Failure<string>(FileErrors.ImageTooLarge);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return Result.Failure<string>(FileErrors.InvalidImage);

        var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            return Result.Failure<string>(new Error("File.InvalidMimeType", "Invalid image MIME type.", StatusCodes.Status400BadRequest));

        var imagesPath = Path.Combine(env.WebRootPath, "images");

        if (!Directory.Exists(imagesPath))
        {
            Directory.CreateDirectory(imagesPath);
        }

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(imagesPath, fileName);

        try
        {
            await using var stream = new FileStream(filePath, FileMode.CreateNew);
            await file.CopyToAsync(stream, cancellationToken);
        }
        catch (IOException)
        {
            return Result.Failure<string>(FileErrors.UploadFailed);
        }

        var resultPath = Path.Combine("images", fileName).Replace("\\", "/");
        return Result.Success(resultPath);
    }

    public Task<Result> DeleteImageAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(imagePath))
            return Task.FromResult(Result.Success());

        var fullPath = Path.Combine(env.WebRootPath, imagePath);


        if (!File.Exists(fullPath)) return Task.FromResult(Result.Success());

        try
        {
            File.Delete(fullPath);
        }
        catch (IOException)
        {
            return Task.FromResult(Result.Failure(FileErrors.DeleteFailed));
        }

        return Task.FromResult(Result.Success());
    }
}


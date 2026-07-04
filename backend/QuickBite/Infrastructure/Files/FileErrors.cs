namespace QuickBite.Infrastructure.Files;

public static class FileErrors
{
    public static readonly Error InvalidImage =
        new("File.InvalidImage", "Invalid image format. Allowed formats are: .jpg, .jpeg, .png, .webp.",
            StatusCodes.Status400BadRequest);

    public static readonly Error ImageTooLarge =
        new("File.ImageTooLarge", "Image size exceeds the maximum allowed limit of 5 MB.",
            StatusCodes.Status400BadRequest);

    public static readonly Error UploadFailed =
        new("File.UploadFailed", "An error occurred while uploading the file.",
            StatusCodes.Status500InternalServerError);

    public static readonly Error DeleteFailed =
        new("File.DeleteFailed", "An error occurred while deleting the file.",
            StatusCodes.Status500InternalServerError);
}



namespace QuickBite.Features.MenuItems.Services;

public class MenuItemService(ApplicationDbContext context, IFileService fileService) : IMenuItemService
{
    public async Task<Result<IEnumerable<MenuItemResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var menuItems = await context.MenuItems
            .AsNoTracking()
            .Select(m => new MenuItemResponse(
                m.Id,
                m.Name,
                m.Description,
                m.Category,
                m.SpecialTag,
                m.Price,
                m.Image,
                m.OrderDetails.Where(od => od.Rating != null && od.OrderHeader.Status == QuickBite.Entities.Enums.OrderStatus.Completed).Average(od => (double?)od.Rating)
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(menuItems.AsEnumerable());
    }

    public async Task<Result<MenuItemResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var menuItem = await context.MenuItems
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MenuItemResponse(
                m.Id,
                m.Name,
                m.Description,
                m.Category,
                m.SpecialTag,
                m.Price,
                m.Image,
                m.OrderDetails.Where(od => od.Rating != null && od.OrderHeader.Status == QuickBite.Entities.Enums.OrderStatus.Completed).Average(od => (double?)od.Rating)
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return menuItem is not null
            ? Result.Success(menuItem)
            : Result.Failure<MenuItemResponse>(MenuItemErrors.NotFound);
    }

    public async Task<Result<MenuItemResponse>> CreateAsync(CreateMenuItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var isDuplicate = await context.MenuItems.AnyAsync(x => x.Name == request.Name, cancellationToken);
        if (isDuplicate)
            return Result.Failure<MenuItemResponse>(MenuItemErrors.DuplicatedName);

        if (request.Image.Length == 0)
            return Result.Failure<MenuItemResponse>(MenuItemErrors.ImageRequired);

        var fileResult = await fileService.SaveImageAsync(request.Image, cancellationToken);

        if (fileResult.IsFailure)
            return Result.Failure<MenuItemResponse>(fileResult.Error);

        var menuItem = request.Adapt<MenuItem>();

        menuItem.Image = fileResult.Value!;

        await context.AddAsync(menuItem, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(menuItem.Adapt<MenuItemResponse>());
    }

    public async Task<Result> UpdateAsync(int id, UpdateMenuItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var currentMenuItem = await context.MenuItems.FindAsync([id], cancellationToken);

        if (currentMenuItem is null)
            return Result.Failure(MenuItemErrors.NotFound);

        var isDuplicate =
            await context.MenuItems.AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);

        if (isDuplicate)
            return Result.Failure(MenuItemErrors.DuplicatedName);

        if (request.Image is { Length: > 0 })
        {
            var deleteResult = await fileService.DeleteImageAsync(currentMenuItem.Image, cancellationToken);

            if (deleteResult.IsFailure)
                return Result.Failure(deleteResult.Error);

            var saveResult = await fileService.SaveImageAsync(request.Image, cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Error);

            currentMenuItem.Image = saveResult.Value!;
        }

        request.Adapt(currentMenuItem);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var menuItem = await context.MenuItems.FindAsync([id], cancellationToken);

        if (menuItem is null)
            return Result.Failure(MenuItemErrors.NotFound);

        var deleteResult = await fileService.DeleteImageAsync(menuItem.Image, cancellationToken);

        if (deleteResult.IsFailure)
            return Result.Failure(deleteResult.Error);

        context.Remove(menuItem);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}


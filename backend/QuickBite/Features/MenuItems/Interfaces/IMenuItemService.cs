namespace QuickBite.Features.MenuItems.Interfaces;

public interface IMenuItemService
{
    Task<Result<IEnumerable<MenuItemResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<MenuItemResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<MenuItemResponse>> CreateAsync(CreateMenuItemRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(int id, UpdateMenuItemRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}


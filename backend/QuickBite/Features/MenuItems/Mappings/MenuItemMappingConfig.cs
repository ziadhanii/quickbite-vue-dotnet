namespace QuickBite.Features.MenuItems.Mappings;

public class MenuItemMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateMenuItemRequest, MenuItem>();

        config.NewConfig<UpdateMenuItemRequest, MenuItem>()
            .Ignore(dest => dest.Image);

        config.NewConfig<MenuItem, MenuItemResponse>();
    }
}


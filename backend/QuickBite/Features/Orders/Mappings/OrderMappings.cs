namespace QuickBite.Features.Orders.Mappings;





public class OrderMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {


        config.NewConfig<OrderDetail, OrderDetailResponse>()
              .Map(dest => dest.Image, src => src.MenuItem.Image);
    }
}


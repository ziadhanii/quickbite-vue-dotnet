
namespace QuickBite.Features.Auth.Mappings;

public class AuthMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ApplicationUser, UserResponse>()
            .Map(dest => dest.Roles, src => new List<string>()); // Roles will be populated manually via UserManager
    }
}


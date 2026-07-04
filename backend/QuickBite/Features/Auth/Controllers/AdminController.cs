namespace QuickBite.Features.Auth.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(IAuthService authService) : BaseApiController
{
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var result = await authService.GetAllUsersAsync(cancellationToken);
        
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}


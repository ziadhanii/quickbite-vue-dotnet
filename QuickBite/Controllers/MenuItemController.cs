namespace QuickBite.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MenuItemController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("")]
    public async Task<ActionResult<ApiResponse>> GetMenuItems()
    {
        return Ok(new ApiResponse
        {
            Result = await db.MenuItems
                .AsNoTracking()
                .ToListAsync(),
            StatusCode = HttpStatusCode.OK
        });
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse>> GetMenuItem(int id)
    {
        var menuItem = await db.MenuItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null)
        {
            return NotFound(new ApiResponse
            {
                Result = null,
                StatusCode = HttpStatusCode.NotFound
            });
        }

        return Ok(new ApiResponse
        {
            Result = menuItem,
            StatusCode = HttpStatusCode.OK
        });
    }
}
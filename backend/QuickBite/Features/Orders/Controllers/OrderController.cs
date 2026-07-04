namespace QuickBite.Features.Orders.Controllers;

[Authorize]
public class OrderController(IOrderService orderService) : BaseApiController
{

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderHeaderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
    {
        var result = await orderService.GetAllAsync(cancellationToken);
        
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderHeaderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(int id, CancellationToken cancellationToken)
    {
        var result = await orderService.GetByIdAsync(id, cancellationToken);
        
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderHeaderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(request, cancellationToken);
        
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetOrder), new { id = result.Value!.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id:int}/pickup")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdatePickup(int id, [FromBody] UpdatePickupRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.UpdatePickupAsync(id, request, cancellationToken);
        
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.UpdateStatusAsync(id, request, cancellationToken);
        
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}

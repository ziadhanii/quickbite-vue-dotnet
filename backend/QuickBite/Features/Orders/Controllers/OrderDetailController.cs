namespace QuickBite.Features.Orders.Controllers;

[Authorize]
public class OrderDetailController(IOrderService orderService) : BaseApiController
{

    [HttpPut("{id:int}/rating")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RateOrderDetail(int id, [FromBody] UpdateOrderRatingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.RateOrderDetailAsync(id, request, cancellationToken);
        
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}

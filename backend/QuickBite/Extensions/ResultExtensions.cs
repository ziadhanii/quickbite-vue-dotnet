namespace QuickBite.Extensions;

public static class ResultExtensions
{
    public static ObjectResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert a successful result to a problem.");

        var problemDetails = new ProblemDetails
        {
            Status = result.Error.StatusCode,
            Title = "Request failed",
            Detail = result.Error.Description
        };

        problemDetails.Extensions["errors"] = new
        {
            code = result.Error.Code,
            message = result.Error.Description
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = result.Error.StatusCode
        };
    }
}


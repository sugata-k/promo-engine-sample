public class CustomSourceHeaderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ISourceMappingService _sourceMappingService;

    public CustomSourceHeaderMiddleware(RequestDelegate next, ISourceMappingService sourceMappingService)
    {
        _next = next;
        _sourceMappingService = sourceMappingService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            var sourceId = context.Request.Headers["source-id"].FirstOrDefault();

            if (!string.IsNullOrEmpty(sourceId))
            {
                var sourceName = await _sourceMappingService.GetSourceNameAsync(sourceId);

                context.Request.Headers["source-name"] = sourceName;
            }

            await _next(context);
        }
        catch (Exception ex)
        {
            // Handle any exceptions that occur during the middleware execution
        }
    }
}
namespace WebApi.Middlewares;

public class ExeptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExeptionMiddleware> _logger;
    
    public ExeptionMiddleware(RequestDelegate next,
        ILogger<ExeptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "ex.Message");
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync(ex.Message);
            _logger.LogError(ex, "An error occurred");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("An error occurred");
        }
    }
}
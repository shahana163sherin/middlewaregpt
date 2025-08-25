namespace middlewaregpt.Middleware
{
    public class CustomeHeaderMiddleware
    {
        private readonly RequestDelegate _next;
        public CustomeHeaderMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Add("X-CustomeHeader","HelloMiddleware");
                return Task.CompletedTask;
            });
            await _next(context);
        }
    }
}

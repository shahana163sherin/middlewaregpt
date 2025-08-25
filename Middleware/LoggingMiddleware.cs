namespace middlewaregpt.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"Http method : {context.Request.Method},URL : {context.Request.Path}");
            await _next(context);
        }
    }
}

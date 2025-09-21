using System.Text;

namespace DICheck
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {       
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            _logger.LogInformation("➡️ Request: {method} {path}{query}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString);

            Console.WriteLine($"➡️ Request: {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");

            if (context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put)
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                string body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
                Console.WriteLine($"📦 Body: {body}");
            }

            await _next(context);
        }
    }


    public class ResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var text = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            Console.WriteLine($"⬅️ Response: {text}");

            await responseBody.CopyToAsync(originalBodyStream);
        }
    }


    public class WorkingHoursMiddleware
    {
        private readonly RequestDelegate _next;

        public WorkingHoursMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var hour = DateTime.Now.Hour;
            if (hour < 9 || hour > 18)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("❌ Access denied: Outside working hours.");
            }
            else
            {
                await _next(context);
            }
        }
    }


}




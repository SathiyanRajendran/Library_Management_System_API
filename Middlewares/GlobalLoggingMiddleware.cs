namespace Library_Management_System.Middlewares
{
    public class GlobalLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalLoggingMiddleware> _logger;

        public GlobalLoggingMiddleware(
            RequestDelegate next,
            ILogger<GlobalLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                _logger.LogInformation(
                    "➡️ Entering {Middleware} | Path: {Path}",
                    nameof(GlobalExceptionMiddleware),
                    context.Request.Path);
                await _next(context);
                _logger.LogInformation(
                     "⬅️ Exiting {Middleware} | Path: {Path}",
                     nameof(GlobalExceptionMiddleware),
                     context.Request.Path);
                        }
            finally
            {
                stopwatch.Stop();

                var request = context.Request;
                var response = context.Response;

                _logger.LogInformation(
                    "HTTP {Method} {Path} responded {StatusCode} in {Elapsed} ms | TraceId: {TraceId}",
                    request.Method,
                    request.Path,
                    response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    context.TraceIdentifier
                );
            }
        }
    }
}

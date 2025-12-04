namespace BookRatingEngine.API.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var logFilePath = "logs.txt";
            if (!File.Exists(logFilePath))
            {
                File.Create(logFilePath).Dispose();
            }

            if (context.Request.ContentType?.Contains("multipart/form-data") == true)
            {
                _logger.LogInformation($"File upload request: {context.Request.Path}");
                await _next(context);
                return;
            }

            context.Request.EnableBuffering();

            var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;

            var requestLog = $"[{DateTime.Now}] REQUEST {context.Request.Method} {context.Request.Path}{context.Request.QueryString}\n" +
                             $"Headers: {string.Join(", ", context.Request.Headers.Select(h => $"{h.Key}: {h.Value}"))}\n" +
                             $"Body: {requestBody}\n";

            await File.AppendAllTextAsync("logs.txt", requestLog);

            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            var responseLog = $"[{DateTime.Now}] RESPONSE {context.Response.StatusCode}\nBody: {responseText}\n\n";
            await File.AppendAllTextAsync("logs.txt", responseLog);

            await responseBody.CopyToAsync(originalBodyStream);
        }
    }

}

using System.Diagnostics;
using System.Text;

namespace TonySuccarBackendAssessment.Middleware
{
    /// <summary>
    /// Middleware to log all HTTP requests and responses
    /// </summary>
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
            // Skip logging for health check endpoints if any
            if (context.Request.Path.StartsWithSegments("/health"))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var requestId = context.TraceIdentifier;

            try
            {
                // Log incoming request
                await LogRequestAsync(context, requestId);

                // Read the body stream and allow it to be read again
                var originalBodyStream = context.Response.Body;
                using (var responseBody = new MemoryStream())
                {
                    context.Response.Body = responseBody;

                    try
                    {
                        // Call the next middleware
                        await _next(context);
                    }
                    finally
                    {
                        stopwatch.Stop();

                        // Log response - MUST happen before copying body back
                        await LogResponseAsync(context, requestId, stopwatch.ElapsedMilliseconds);

                        // Copy the response body to the original stream
                        responseBody.Seek(0, SeekOrigin.Begin);
                        await responseBody.CopyToAsync(originalBodyStream);
                    }
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError($"[{requestId}] Request failed after {stopwatch.ElapsedMilliseconds}ms. Exception: {ex.Message}");
                throw;
            }
        }

        private async Task LogRequestAsync(HttpContext context, string requestId)
        {
            var request = context.Request;
            var logLevel = LogLevel.Information;

            // Build request details
            var requestLog = new StringBuilder();
            requestLog.AppendLine("??????????????????????????????????????????????????????????????????????????????????");
            requestLog.AppendLine($"? [REQUEST ID: {requestId}]");
            requestLog.AppendLine($"? {request.Method} {request.Path}{request.QueryString}");
            requestLog.AppendLine($"? Host: {request.Host}");
            requestLog.AppendLine($"? Content-Type: {request.ContentType}");
            requestLog.AppendLine($"? User-Agent: {(request.Headers.UserAgent.Count > 0 ? request.Headers.UserAgent : "N/A")}");

            // Log request headers
            if (request.Headers.Any())
            {
                requestLog.AppendLine("? Headers:");
                foreach (var header in request.Headers)
                {
                    // Skip sensitive headers
                    if (!IsSensitiveHeader(header.Key))
                    {
                        requestLog.AppendLine($"?   {header.Key}: {string.Join(", ", header.Value)}");
                    }
                }
            }

            // Log request body for certain content types
            if (request.ContentLength > 0 && IsLoggableContentType(request.ContentType))
            {
                request.EnableBuffering(); // Allow body to be read multiple times
                
                using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    var body = await reader.ReadToEndAsync();
                    if (!string.IsNullOrEmpty(body))
                    {
                        // Truncate very large bodies
                        if (body.Length > 2000)
                        {
                            requestLog.AppendLine($"? Body (truncated): {body.Substring(0, 2000)}...");
                        }
                        else
                        {
                            requestLog.AppendLine($"? Body: {body}");
                        }
                    }
                }

                request.Body.Position = 0; // Reset stream position
            }

            requestLog.AppendLine("??????????????????????????????????????????????????????????????????????????????????");

            _logger.Log(logLevel, requestLog.ToString());
        }

        private async Task LogResponseAsync(HttpContext context, string requestId, long elapsedMilliseconds)
        {
            var response = context.Response;
            var logLevel = response.StatusCode >= 500 ? LogLevel.Error : 
                          response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;

            // Build response details
            var responseLog = new StringBuilder();
            responseLog.AppendLine("??????????????????????????????????????????????????????????????????????????????????");
            responseLog.AppendLine($"? [RESPONSE ID: {requestId}] [{elapsedMilliseconds}ms]");
            responseLog.AppendLine($"? Status: {response.StatusCode} {GetStatusDescription(response.StatusCode)}");
            responseLog.AppendLine($"? Content-Type: {response.ContentType}");
            responseLog.AppendLine($"? Content-Length: {response.ContentLength}");

            // Log response headers
            if (response.Headers.Any())
            {
                responseLog.AppendLine("? Headers:");
                foreach (var header in response.Headers)
                {
                    if (!IsSensitiveHeader(header.Key))
                    {
                        responseLog.AppendLine($"?   {header.Key}: {string.Join(", ", header.Value)}");
                    }
                }
            }

            // Log response body for certain content types
            if (response.Body.CanSeek && IsLoggableContentType(response.ContentType))
            {
                try
                {
                    // Save current position
                    var currentPosition = response.Body.Position;
                    
                    // Seek to beginning to read the body
                    response.Body.Seek(0, SeekOrigin.Begin);

                    using (var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true))
                    {
                        var body = await reader.ReadToEndAsync();
                        if (!string.IsNullOrEmpty(body))
                        {
                            // Truncate very large bodies
                            if (body.Length > 2000)
                            {
                                responseLog.AppendLine($"? Body (truncated): {body.Substring(0, 2000)}...");
                            }
                            else
                            {
                                responseLog.AppendLine($"? Body: {body}");
                            }
                        }
                    }

                    // CRITICAL: Reset position to end so the entire body is written to client
                    response.Body.Seek(0, SeekOrigin.End);
                }
                catch (Exception ex)
                {
                    responseLog.AppendLine($"? Error reading response body: {ex.Message}");
                }
            }

            responseLog.AppendLine("??????????????????????????????????????????????????????????????????????????????????");

            _logger.Log(logLevel, responseLog.ToString());
        }

        /// <summary>
        /// Determines if a header is sensitive and should not be logged
        /// </summary>
        private bool IsSensitiveHeader(string headerName)
        {
            var sensitiveHeaders = new[] 
            { 
                "authorization", 
                "authentication", 
                "cookie", 
                "x-api-key", 
                "x-auth-token",
                "password",
                "secret"
            };

            return sensitiveHeaders.Any(h => headerName.Equals(h, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Determines if a content type should have its body logged
        /// </summary>
        private bool IsLoggableContentType(string? contentType)
        {
            if (string.IsNullOrEmpty(contentType))
                return false;

            var loggableTypes = new[] 
            { 
                "application/json", 
                "application/x-www-form-urlencoded",
                "text/plain",
                "text/html"
            };

            return loggableTypes.Any(type => contentType.Contains(type, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets a human-readable description of HTTP status code
        /// </summary>
        private string GetStatusDescription(int statusCode)
        {
            return statusCode switch
            {
                200 => "OK",
                201 => "Created",
                204 => "No Content",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                409 => "Conflict",
                500 => "Internal Server Error",
                503 => "Service Unavailable",
                _ => "Unknown"
            };
        }
    }
}

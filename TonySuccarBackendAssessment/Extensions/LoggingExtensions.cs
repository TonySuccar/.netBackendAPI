namespace TonySuccarBackendAssessment.Extensions
{
    /// <summary>
    /// Extension methods for adding logging to the application
    /// </summary>
    public static class LoggingExtensions
    {
        /// <summary>
        /// Adds logging configuration to the application
        /// </summary>
        public static IServiceCollection AddApplicationLogging(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure logging
            services.AddLogging(configure =>
            {
                configure.ClearProviders();
                configure.AddConsole();
                configure.AddDebug();

                // Set log levels
                configure.SetMinimumLevel(LogLevel.Information);
                
                // Suppress noisy logs
                configure.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
                configure.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
            });

            return services;
        }

        /// <summary>
        /// Registers request logging middleware
        /// </summary>
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<TonySuccarBackendAssessment.Middleware.RequestLoggingMiddleware>();
        }
    }
}

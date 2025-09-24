using Platform.Caching.InMemory;
using Platform.Caching.Shared;
using Platform.Monitoring;
using Platform.Monitoring.Shared;
using Polly;
using Polly.Extensions.Http;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Json;
using ServiceLayer.DownstreamServices;
using ServiceLayer.DownstreamServices.Shared.Behaviours;
using ServiceLayer.DownstreamServices.Shared.Settings;
using ServiceLayer.Shelf;
using ServiceLayer.Shelf.Shared.Behaviours;

namespace ShelfServiceApi.Extensions
{
    public static class ShelfServiceExtensions
    {
        /// <summary>
        /// AddSanctionService
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void AddShelfService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            //TODO: Provide more detailed setup of structured logging
            services.AddSerilog();

            //TODO: Experiment with optimal retry strategies based on required user experience
            services
                .AddHttpClient(nameof(DownstreamServiceWrapper), client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                })
                .AddPolicyHandler((serviceProvider, request) =>
                {
                    var logger = serviceProvider.GetRequiredService<ILogger<DownstreamServiceWrapper>>();
                    return GetRetryPolicy(logger);
                });

            //TODO: Load appropriate cache for environment
            services.AddMemoryCache();

            //TODO: Implement service discovery to locate downstream services
            services.AddSingleton(typeof(DownstreamServiceSettings), c =>
            {
                var config = new DownstreamServiceSettings { };
                configuration.GetSection(nameof(DownstreamServiceSettings)).Bind(config);
                return config;
            });

            //TODO: Implement distributed cache for production usage
            services.AddSingleton<IAppCache, InMemoryCache>();

            //TODO: implement more sophisticated telemetry libraries
            services.AddSingleton<IPerformanceLogger, BasicPerformanceLogger>();
            services.AddSingleton<IDownstreamServiceWrapper, DownstreamServiceWrapper>();
            services.AddSingleton<IShelfService, ShelfService>();

            //TODO: Provide more detailed api documentation
            services.AddSwaggerGen();
        }

        static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ILogger<DownstreamServiceWrapper> logger)
        {
            var jitter = new Random();
            return HttpPolicyExtensions
                .HandleTransientHttpError() // Handles 408, 429, 5xx errors
                .Or<TimeoutException>() // Handles timeouts
                .WaitAndRetryAsync(
                    retryCount: 3, // Retry up to 3 times
                    sleepDurationProvider: retryAttempt =>
                        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)) + // Exponential backoff: 2s, 4s, 8s
                        TimeSpan.FromMilliseconds(jitter.Next(0, 100)), // Jitter: 0-100ms
                    onRetryAsync: (outcome, timespan, retryAttempt, context) =>
                    {
                        logger.LogWarning("Retry {retryAttempt} after {timeout}ms due to: {cause}", retryAttempt, timespan.TotalMilliseconds, outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString());
                        return Task.CompletedTask;
                    });
        }

        public static void AddSerilog(this IServiceCollection services)
        {
            Log.Logger = ConfigureLogger();
            services.AddLogging(lb =>
            {
                lb.AddSerilog(Log.Logger, true);
            });
        }

        public static Logger ConfigureLogger()
        {
            var loggerConfiguration = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Default", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.WithProcessId()
                .Enrich.WithThreadId()
                .Enrich.WithMachineName()
                .Enrich.FromLogContext()
                .WriteTo.Console(new JsonFormatter());

            var logger = loggerConfiguration.CreateLogger();

            return logger;
        }
    }
}
using Microsoft.Extensions.Logging;
using Platform.Monitoring.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;


namespace Platform.Monitoring
{
    public class BasicPerformanceLogger : IPerformanceLogger
    {
        private ILogger<BasicPerformanceLogger> _logger;

        public BasicPerformanceLogger(ILogger<BasicPerformanceLogger> logger)
        {
            _logger = logger;
        }

        public delegate Task<T> TimedOperation<T>(string operationName, Func<Task<T>> operation, Dictionary<string, string>? logContext = null, long warningThresholdMs = 500);

        public async Task<T> LogPerformanceAsync<T>(string operationName, Func<Task<T>> operation, Dictionary<string, string>? logContext = null, long warningThresholdMs = 500)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                T result = await operation();
                stopwatch.Stop();

                var logProperties = new Dictionary<string, object>
                {
                    { "Operation", operationName },
                    { "ElapsedMs", stopwatch.ElapsedMilliseconds }
                };

                // Add additional context if provided
                if (logContext != null)
                {
                    foreach (var kvp in logContext)
                    {
                        logProperties[kvp.Key] = kvp.Value;
                    }
                }

                _logger.LogInformation(
                    "Operation {Operation} completed in {ElapsedMs}ms",
                    logProperties["Operation"],
                    logProperties["ElapsedMs"]);

                if (stopwatch.ElapsedMilliseconds > warningThresholdMs)
                {
                    _logger.LogWarning(
                        "Slow operation {Operation} took {ElapsedMs}ms",
                        logProperties["Operation"],
                        logProperties["ElapsedMs"]);
                }

                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                var logProperties = new Dictionary<string, object>
                {
                    { "Operation", operationName },
                    { "ElapsedMs", stopwatch.ElapsedMilliseconds }
                };

                if (logContext != null)
                {
                    foreach (var kvp in logContext)
                    {
                        logProperties[kvp.Key] = kvp.Value;
                    }
                }

                _logger.LogError(
                    ex,
                    "Operation {Operation} failed after {ElapsedMs}ms",
                    logProperties["Operation"],
                    logProperties["ElapsedMs"]);

                throw;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Platform.Monitoring.Shared
{
    public interface IPerformanceLogger
    {
        Task<T> LogPerformanceAsync<T>(string operationName, Func<Task<T>> operation, Dictionary<string, string>? logContext = null, long warningThresholdMs = 500);
    }
}

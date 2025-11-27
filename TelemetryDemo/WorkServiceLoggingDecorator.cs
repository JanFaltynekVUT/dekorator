using Microsoft.Extensions.Logging;
using System.Diagnostics;

public class WorkServiceLoggingDecorator : IWorkService
{
    private readonly IWorkService _inner;
    private readonly ILogger<WorkServiceLoggingDecorator> _logger;

    public WorkServiceLoggingDecorator(
        IWorkService inner,
        ILogger<WorkServiceLoggingDecorator> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public int Compute(int iterations)
    {
        _logger.LogInformation($"Compute START: iterací {iterations}");

        var result = _inner.Compute(iterations);

        _logger.LogInformation($"Compute END: výsledek {result}");
        return result;
    }
}

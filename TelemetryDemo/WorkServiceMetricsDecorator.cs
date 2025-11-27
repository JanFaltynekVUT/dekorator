using System.Diagnostics;

public class WorkServiceMetricsDecorator : IWorkService
{
    private readonly IWorkService _inner;
    private readonly MetricCollector _metrics;

    public WorkServiceMetricsDecorator(
        IWorkService inner,
        MetricCollector metrics)
    {
        _inner = inner;
        _metrics = metrics;
    }

    public int Compute(int iterations)
    {
        var sw = Stopwatch.StartNew();
        var result = _inner.Compute(iterations);
        sw.Stop();

        _metrics.Record("ComputeTime", sw.ElapsedMilliseconds);

        return result;
    }
}

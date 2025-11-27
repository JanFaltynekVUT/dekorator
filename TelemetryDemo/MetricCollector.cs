using System;
using System.Collections.Generic;

public class MetricCollector
{
    private readonly Dictionary<string, List<long>> _metrics = new();

    public void Record(string name, long value)
    {
        if (!_metrics.ContainsKey(name))
            _metrics[name] = new List<long>();

        _metrics[name].Add(value);
    }

    public void PrintMetrics()
    {
        Console.WriteLine("\n=== METRIKY ===");

        foreach (var entry in _metrics)
        {
            long avg = (long)entry.Value.Average();
            Console.WriteLine($"{entry.Key}: průměr {avg} ms (počet měření {entry.Value.Count})");
        }
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection();

// Logging to console
services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Information);
});

// Metrics
services.AddSingleton<MetricCollector>();

// 1) Registrace základní služby
services.AddTransient<WorkService>();

// 2) Registrace IWorkService pomocí dekorátorů
services.AddTransient<IWorkService>(provider =>
{
    var logger = provider.GetRequiredService<ILogger<WorkServiceLoggingDecorator>>();
    var metrics = provider.GetRequiredService<MetricCollector>();

    var core = provider.GetRequiredService<WorkService>();
    var decorated1 = new WorkServiceLoggingDecorator(core, logger);
    var decorated2 = new WorkServiceMetricsDecorator(decorated1, metrics);

    return decorated2;   // toto dostane aplikace
});

var provider = services.BuildServiceProvider();

var workService = provider.GetRequiredService<IWorkService>();

int result = workService.Compute(5_000_000);

Console.WriteLine($"\nVýsledek: {result}");

provider.GetRequiredService<MetricCollector>().PrintMetrics();

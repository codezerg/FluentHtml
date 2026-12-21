using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Codezerg.FluentHtml.Perf;

// Starts Kestrel on localhost and hammers it with concurrent requests.
// Client and server share the machine, so absolute numbers are lower than a real deployment;
// the comparison between endpoints is what matters.
public static class LoadTest
{
    private const int Concurrency = 50;
    private static readonly TimeSpan Warmup = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(10);

    public static async Task RunAsync()
    {
        var orders = Pages.Orders(100);
        var prerendered = Pages.OrdersPage(orders, "open").Render();

        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:5399");
        var app = builder.Build();

        var pages = app.MapGroup("").RendersHtml();
        pages.MapGet("/page", () => Pages.OrdersPage(orders, "open"));                 // build + render per request
        app.MapGet("/static", () => Results.Content(prerendered, "text/html"));       // the same bytes, prebuilt: the baseline
        pages.MapGet("/fragment", () => Pages.Card(orders[6]));                         // a small htmx-style response

        await app.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5399") };
        client.DefaultRequestHeaders.ConnectionClose = false;

        Console.WriteLine($"{Concurrency} concurrent clients, {Duration.TotalSeconds:0} s per endpoint after {Warmup.TotalSeconds:0} s warm-up, {Environment.ProcessorCount} cores, server GC");
        Console.WriteLine($"{"endpoint",-10} {"req/s",9} {"p50 ms",8} {"p99 ms",8} {"max ms",8} {"KB/resp",8} {"alloc/req",10} {"gen0",6} {"gen1",6} {"gen2",6} {"errors",7}");
        foreach (var path in new[] { "/static", "/page", "/fragment" })
            await Measure(client, path);

        await app.StopAsync();
    }

    private static async Task Measure(HttpClient client, string path)
    {
        await Hammer(client, path, Warmup, null);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var gen0 = GC.CollectionCount(0);
        var gen1 = GC.CollectionCount(1);
        var gen2 = GC.CollectionCount(2);
        var allocated = GC.GetTotalAllocatedBytes(precise: true);

        var latencies = new List<double>[Concurrency];
        for (int i = 0; i < Concurrency; i++)
            latencies[i] = new List<double>(100_000);
        var (count, errors, bytes) = await Hammer(client, path, Duration, latencies);

        var allocPerRequest = (GC.GetTotalAllocatedBytes(precise: true) - allocated) / Math.Max(1, count);
        var all = latencies.SelectMany(l => l).OrderBy(x => x).ToArray();
        double P(double q) => all.Length == 0 ? 0 : all[Math.Min(all.Length - 1, (int)(q * all.Length))];

        Console.WriteLine($"{path,-10} {count / Duration.TotalSeconds,9:N0} {P(0.50),8:0.00} {P(0.99),8:0.00} {all.LastOrDefault(),8:0.00} {bytes / Math.Max(1, count) / 1024.0,8:0.0} {allocPerRequest / 1024.0,8:0.0} KB {GC.CollectionCount(0) - gen0,6} {GC.CollectionCount(1) - gen1,6} {GC.CollectionCount(2) - gen2,6} {errors,7}");
    }

    // Note: allocations include the client side of each request, which is the same for every endpoint.
    private static async Task<(long Count, long Errors, long Bytes)> Hammer(HttpClient client, string path, TimeSpan duration, List<double>[]? latencies)
    {
        long count = 0, errors = 0, bytes = 0;
        var stopAt = Stopwatch.GetTimestamp() + (long)(duration.TotalSeconds * Stopwatch.Frequency);
        var workers = Enumerable.Range(0, Concurrency).Select(async worker =>
        {
            while (Stopwatch.GetTimestamp() < stopAt)
            {
                var start = Stopwatch.GetTimestamp();
                try
                {
                    using var response = await client.GetAsync(path);
                    var body = await response.Content.ReadAsByteArrayAsync();
                    if (!response.IsSuccessStatusCode)
                        Interlocked.Increment(ref errors);
                    Interlocked.Add(ref bytes, body.Length);
                }
                catch
                {
                    Interlocked.Increment(ref errors);
                }
                latencies?[worker].Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                Interlocked.Increment(ref count);
            }
        });
        await Task.WhenAll(workers);
        return (count, errors, bytes);
    }
}

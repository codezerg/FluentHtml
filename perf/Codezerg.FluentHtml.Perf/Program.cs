// Performance checks for Codezerg.FluentHtml.
//   dotnet run -c Release -- bench    BenchmarkDotNet: speed and memory of building and rendering
//   dotnet run -c Release -- load     Kestrel under load: requests per second, latency, memory per request
//   dotnet run -c Release -- safety   many threads rendering one tree, and deep nesting
using System.Collections.Concurrent;
using System.Diagnostics;
using BenchmarkDotNet.Running;
using Codezerg.FluentHtml;
using Codezerg.FluentHtml.Perf;
using static Codezerg.FluentHtml.Html;

var mode = args.FirstOrDefault() ?? "bench";
switch (mode)
{
    case "bench":
        BenchmarkRunner.Run<Benchmarks>(args: args.Skip(1).ToArray());
        break;
    case "load":
        await LoadTest.RunAsync();
        break;
    case "safety":
        Safety.Run();
        break;
    default:
        Console.WriteLine("Use: bench | load | safety");
        break;
}

static class Safety
{
    public static void Run()
    {
        // One tree, rendered from many threads at once: every result must be identical.
        var page = Pages.OrdersPage(Pages.Orders(200), "open");
        var expected = page.Render();
        var results = new ConcurrentBag<bool>();
        Parallel.For(0, 2_000, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount * 2 }, _ => results.Add(page.Render() == expected));
        Console.WriteLine($"Shared tree, 2,000 parallel renders on {Environment.ProcessorCount} cores: {(results.All(r => r) ? "all identical" : "DIFFERENT OUTPUT")}");

        // Building trees in parallel (the normal case: one tree per request).
        var different = 0;
        Parallel.For(0, 2_000, i => { if (Pages.Card(new Order(i, "C", "open", 1, DateTime.Today)).Render().Length == 0) Interlocked.Increment(ref different); });
        Console.WriteLine($"2,000 trees built in parallel: {(different == 0 ? "ok" : "FAILED")}");

        // Deep nesting: rendering is recursive, so check how deep is safe on the default 1 MB stack.
        foreach (var depth in new[] { 100, 1_000, 5_000, 10_000 })
        {
            Node node = text("x");
            for (int i = 0; i < depth; i++)
                node = div(node);
            var thread = new Thread(() =>
            {
                try { Console.WriteLine($"Nesting depth {depth,6}: ok ({node.Render().Length:N0} chars)"); }
                catch (Exception e) { Console.WriteLine($"Nesting depth {depth,6}: {e.GetType().Name}"); }
            }, maxStackSize: 1024 * 1024);
            thread.Start();
            thread.Join();
        }
    }
}

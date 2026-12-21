using BenchmarkDotNet.Attributes;
using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Perf;

[MemoryDiagnoser]
[ShortRunJob]
public class Benchmarks
{
    private List<Order> _orders100 = null!;
    private List<Order> _orders10k = null!;
    private Order _order = null!;
    private Node _prebuilt100 = null!;
    private string _messyText = null!;

    [GlobalSetup]
    public void Setup()
    {
        _orders100 = Pages.Orders(100);
        _orders10k = Pages.Orders(10_000);
        _order = _orders100[6];
        _prebuilt100 = Pages.OrdersPage(_orders100, "open");
        _messyText = string.Concat(Enumerable.Repeat("Fish & chips <b>\"quoted\"</b> ", 200));

        if (Pages.OrdersPage(_orders100, "open").Render() != Pages.OrdersPageByHand(_orders100, "open"))
            throw new InvalidOperationException("The hand-written page differs from the library's page; the comparison would be unfair.");
    }

    [Benchmark(Description = "Card: build + render")]
    public string Card() => Pages.Card(_order).Render();

    [Benchmark(Description = "Page, 100 rows: by hand (StringBuilder)", Baseline = true)]
    public string Page100ByHand() => Pages.OrdersPageByHand(_orders100, "open");

    [Benchmark(Description = "Page, 100 rows: build + render")]
    public string Page100() => Pages.OrdersPage(_orders100, "open").Render();

    [Benchmark(Description = "Page, 100 rows: build only")]
    public Node Page100BuildOnly() => Pages.OrdersPage(_orders100, "open");

    [Benchmark(Description = "Page, 100 rows: render only")]
    public string Page100RenderOnly() => _prebuilt100.Render();

    [Benchmark(Description = "Page, 10,000 rows: build + render")]
    public string Page10k() => Pages.OrdersPage(_orders10k, "open").Render();

    [Benchmark(Description = "6 KB of text needing escapes")]
    public string Escaping() => p(_messyText).Render();
}

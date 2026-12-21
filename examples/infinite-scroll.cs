#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.FluentHtml.AspNetCore@1.0.0
using Codezerg.FluentHtml;
using static Codezerg.FluentHtml.Html;

// Infinite scroll: the next page loads when the last row scrolls into view.
// The same pattern as https://htmx.org/examples/infinite-scroll/
var app = WebApplication.Create(args);
var pages = app.MapGroup("").RendersHtml();

pages.MapGet("/", () =>
    html(head(title("Infinite scroll"), htmx("2.0.4"), style(Css)),
        body(
            h1("Agents"),
            table(
                thead(tr(th("#"), th("Name"), th("Code"))),
                tbody(Rows(page: 1))))));

pages.MapGet("/rows", (int page) => Rows(page));

app.Run();

// One page of rows. The last row asks for the next page when it appears, and puts it after itself.
static Node Rows(int page)
{
    const int size = 25;
    var first = (page - 1) * size + 1;
    return each(Enumerable.Range(first, size), n =>
        tr(when(n == first + size - 1, () => group(_hx_get($"/rows?page={page + 1}"), _hx_trigger("revealed"), _hx_swap("afterend"))),
            td(n.ToString()),
            td($"Agent {n}"),
            td((n * 7919 % 65536).ToString("X4"))));
}

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 30rem; margin: 3rem auto; padding: 0 1rem; }
        table { width: 100%; border-collapse: collapse; }
        th, td { text-align: left; padding: .4rem; border-bottom: 1px solid #eee; }
        td:last-child { font-family: ui-monospace, monospace; }
        """;
}

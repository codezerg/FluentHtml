#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.FluentHtml.AspNetCore@1.0.0
using Codezerg.FluentHtml;
using static Codezerg.FluentHtml.Html;

// Active search: the table filters as you type. The same pattern as https://htmx.org/examples/active-search/
(string Name, string Email)[] people =
[
    ("Ada Lovelace", "ada@example.com"), ("Alan Turing", "alan@example.com"), ("Grace Hopper", "grace@example.com"),
    ("Linus Torvalds", "linus@example.com"), ("Margaret Hamilton", "margaret@example.com"), ("Dennis Ritchie", "dennis@example.com"),
    ("Barbara Liskov", "barbara@example.com"), ("Ken Thompson", "ken@example.com"), ("Frances Allen", "frances@example.com"),
    ("Donald Knuth", "donald@example.com"), ("Radia Perlman", "radia@example.com"), ("John Carmack", "john@example.com"),
];

var app = WebApplication.Create(args);
var pages = app.MapGroup("").RendersHtml();

pages.MapGet("/", () =>
    html(head(title("Active search"), htmx("2.0.4"), style(Css)),
        body(
            h1("Search people"),
            input(_type("search"), _name("q"), _placeholder("Type a name or an email…"), _autofocus(),
                _hx_get("/search"), _hx_trigger("input changed delay:300ms, search"), _hx_target("#results")),
            table(
                thead(tr(th("Name"), th("Email"))),
                tbody(_id("results"), Rows(people))))));

pages.MapGet("/search", (string? q) =>
    Rows(people.Where(person => string.IsNullOrWhiteSpace(q)
        || person.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
        || person.Email.Contains(q, StringComparison.OrdinalIgnoreCase))));

app.Run();

static Node Rows(IEnumerable<(string Name, string Email)> found) =>
    found.Any()
        ? each(found, person => tr(td(person.Name), td(a(person.Email).href($"mailto:{person.Email}"))))
        : tr(td(_colspan(2), _class("empty"), "No one found."));

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 36rem; margin: 3rem auto; padding: 0 1rem; }
        input { font: inherit; width: 100%; padding: .5rem; box-sizing: border-box; }
        table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
        th, td { text-align: left; padding: .4rem; border-bottom: 1px solid #eee; }
        .empty { color: #999; }
        """;
}

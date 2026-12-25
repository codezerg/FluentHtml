#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.FluentHtml.AspNetCore@1.0.1
using Codezerg.FluentHtml;
using static Codezerg.FluentHtml.Html;

var count = 0;
var app = WebApplication.Create(args);
var pages = app.MapGroup("").RendersHtml();

pages.MapGet("/", () =>
    html(head(title("Counter"), htmx("2.0.4")),
        body(h1("Counter"), Counter(count))));

pages.MapPost("/click", () => Counter(++count));

app.Run();

static Element Counter(int n) =>
    button(_hx_post("/click"), _hx_swap("outerHTML"), $"Clicks: {n}");

// A shopping list with htmx. Run it with `dotnet run` and open the URL it prints.
using Codezerg.FluentHtml;
using Codezerg.FluentHtml.Demo;

var app = WebApplication.Create(args);
var list = new ShoppingList();

// Endpoints in this group return pages and fragments directly.
var pages = app.MapGroup("").RendersHtml();

// The whole page, or only the list when htmx asks (the filter box does).
pages.MapGet("/", (HttpRequest request, string? q) =>
    request.IsHtmx() ? Views.Items(list.Find(q)) : Views.Home(list.Find(q), q));

pages.MapPost("/items", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    list.Add(form["name"].ToString());
    return Views.Items(list.Find(null));
});

pages.MapPost("/items/{id:int}/toggle", (int id) =>
{
    list.Toggle(id);
    return Views.Items(list.Find(null));
});

pages.MapDelete("/items/{id:int}", (int id) =>
{
    list.Remove(id);
    return Views.Items(list.Find(null));
});

app.Run();

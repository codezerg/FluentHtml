using Microsoft.AspNetCore.Http;
using Xunit;
using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Tests;

// The README's examples, so they keep compiling and keep saying what they render.
public class ReadmeTests
{
    private record Product(int Id, string Name, string Description);

    private record User(string Name, bool IsAdmin, bool HasMail);

    private static Element ProductCard(Product product) =>
        article(_class("card"),
            h2(product.Name),
            p(product.Description),
            a("Details").href($"/products/{product.Id}"));

    private static Node SiteHeader() => header(a("Shop").href("/"));

    private static Node Layout(string pageTitle, params Node[] content) =>
        html(_lang("en"),
            head(
                meta(_charset("utf-8")),
                meta(_name("viewport"), _content("width=device-width, initial-scale=1")),
                title(pageTitle),
                link(_rel("stylesheet"), _href("/app.css")),
                htmx("2.0.4")),
            body(
                SiteHeader(),
                main(content),
                footer(p("© 2026"))));

    private static Node Home(IEnumerable<Product> products) =>
        Layout("Shop",
            h1("Our products"),
            div(_class("grid"), each(products, ProductCard)));

    private static Group PrimaryButton() => group(_class("btn btn-primary"), _type("button"));

    private static Node Page(HttpRequest request, string pageTitle, params Node[] content) =>
        request.IsHtmx() ? group(content) : Layout(pageTitle, content);

    [Fact]
    public void The_five_rules()
    {
        Assert.Equal("<div><h1>Hello</h1><p>Welcome.</p></div>", div(h1("Hello"), p("Welcome.")).Render());
        Assert.Equal("<p>Fish &amp; chips</p>", p("Fish & chips").Render());
        Assert.Equal("<p>Read the <a href=\"/docs\">docs</a>.</p>", p("Read the ", a("docs").href("/docs"), ".").Render());
        Assert.Equal(a(_href("/"), _class("nav"), "Home").Render(), a("Home").href("/").@class("nav").Render());

        var users = new[] { new User("Ann", true, false), new User("Bo", false, true) };
        var steps = new[] { "Mix", "Bake" };
        Assert.Equal("<ul><li>Ann</li><li>Bo</li></ul>", ul(users.Select(u => li(u.Name))).Render());
        Assert.Equal("<ul><li>Everyone</li><li>Ann</li><li>Bo</li></ul>", ul(li("Everyone"), each(users, u => li(u.Name))).Render());
        Assert.Equal("<ol><li>1. Mix</li><li>2. Bake</li></ol>", ol(each(steps, (step, i) => li($"{i + 1}. {step}"))).Render());

        var user = users[1];
        Assert.Equal("<nav><a href=\"/\">Home</a><span>Bo</span><strong>New mail</strong></nav>",
            nav(
                a("Home").href("/"),
                when(user.IsAdmin, a("Admin").href("/admin")),
                when(user != null, () => span(user.Name)),
                user.HasMail ? strong("New mail") : null).Render());
    }

    [Fact]
    public void Attribute_details()
    {
        bool isCurrent = false, isLocked = true;
        string maybeNull = null;
        Assert.Equal("<a class=\"btn\">x</a>", a(_class("btn"), _class("active", isCurrent), "x").Render());
        Assert.Equal("<a>x</a>", a(_title(maybeNull), "x").Render());
        Assert.Equal("<input required disabled>", input(_required(), _disabled(isLocked)).Render());
        Assert.Equal("<input maxlength=\"80\">", input(_maxlength(80)).Render());
    }

    [Fact]
    public void Components()
    {
        var html = Home(new[] { new Product(1, "Tea", "Green") }).Render();
        Assert.StartsWith("<!DOCTYPE html>\n<html lang=\"en\"><head><meta charset=\"utf-8\">", html);
        Assert.Contains("<div class=\"grid\"><article class=\"card\"><h2>Tea</h2>", html);

        Assert.Equal("<button class=\"btn btn-primary\" type=\"button\">Save</button>", button(PrimaryButton(), "Save").Render());
        Assert.Equal("<article class=\"card featured\"><h2>Tea</h2><p>Green</p><a href=\"/products/1\">Details</a></article>",
            ProductCard(new Product(1, "Tea", "Green")).@class("featured").Render());

        var htmxRequest = new DefaultHttpContext().Request;
        htmxRequest.Headers["HX-Request"] = "true";
        Assert.Equal("<p>Hi</p>", Page(htmxRequest, "T", p("Hi")).Render());
    }

    [Fact]
    public void Htmx()
    {
        Assert.Equal("<input type=\"search\" name=\"q\" hx-get=\"/search\" hx-trigger=\"input changed delay:300ms\" hx-target=\"#results\">",
            input(_type("search"), _name("q"), _hx_get("/search"), _hx_trigger("input changed delay:300ms"), _hx_target("#results")).Render());
        Assert.Equal("<button hx-delete=\"/items/7\" hx-confirm=\"Sure?\" hx-swap=\"outerHTML swap:200ms\">Delete</button>",
            button("Delete").hx_delete("/items/7").hx_confirm("Sure?").hx_swap("outerHTML swap:200ms").Render());
    }

    [Fact]
    public void When_you_need_more()
    {
        Assert.Equal("<sl-button variant=\"primary\">Save</sl-button>", tag("sl-button", _attr("variant", "primary"), "Save").Render());
        Assert.Equal("<div x-data=\"{ open: false }\" hx-preserve></div>", div(_attr("x-data", "{ open: false }"), _attr("hx-preserve")).Render());
        Assert.Equal("<li>a</li><li>b</li>", group(li("a"), li("b")).Render());
        Assert.Equal("<!-- cached 5 min -->", comment("cached 5 min").Render());
        Assert.Equal("<div class=\"card\"><h2>Title</h2></div>", div().@class("card").content(h2("Title")).Render());
        Assert.Equal("<p>No</p>", @if(false, () => p("Yes"), () => p("No")).Render());
    }
}

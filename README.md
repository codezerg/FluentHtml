<img src="https://raw.githubusercontent.com/codezerg/FluentHtml/main/docs/icon.png" width="72" align="right" alt="">

# FluentHtml

[![NuGet](https://img.shields.io/nuget/v/Codezerg.FluentHtml.AspNetCore.svg?label=nuget)](https://www.nuget.org/packages/Codezerg.FluentHtml.AspNetCore)
[![CI](https://github.com/codezerg/FluentHtml/actions/workflows/ci.yml/badge.svg)](https://github.com/codezerg/FluentHtml/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/codezerg/FluentHtml/blob/main/LICENSE)

**HTML in plain C#.** Pages are just functions you can refactor. No templates, no build step, nothing to learn but five rules.

A whole web app, in one file:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.FluentHtml.AspNetCore@1.0.0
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
```

Save it as `app.cs` and run it:

```
dotnet run app.cs
```

Open the address it prints and click the button. htmx posts the click, the server answers with a new button, and htmx swaps it in. You wrote no JavaScript, no template and no project file. (One-file apps need .NET 10.)

## Why it's pleasant

- **It's just C#.** IntelliSense, rename, find references and go to definition all work. A typo is a compile error, not a blank spot on the page.
- **Pages are functions.** Layouts, partials and components are methods that take data and return HTML. No new syntax, no files to keep in sync.
- **It reads like HTML.** Tags are named like tags. Strings are text. Attributes go up front, where you'd write them in HTML.
- **No surprises.** Output is exactly what you wrote, with no added whitespace. Text is encoded by default. `<html>` brings its own doctype.
- **Made for htmx.** Every htmx attribute is there, and the ASP.NET Core helpers return pages and fragments straight from endpoints.
- **Fast.** A 100-row page builds and renders in 0.13 ms, 1.6 times as long as the same page written by hand with a `StringBuilder`. One machine serves 20,000 such pages a second. [The benchmarks](https://github.com/codezerg/FluentHtml/tree/main/perf/Codezerg.FluentHtml.Perf) are in the repo.
- **Your AI assistant gets it right.** [`Codezerg.FluentHtml.llms.txt`](https://github.com/codezerg/FluentHtml/blob/main/Codezerg.FluentHtml.llms.txt) describes the whole library in one file. It was tested with a small model (Claude Haiku) until it wrote every test task correctly. Point your assistant at it.

## Why not Razor?

The same card, both ways. In Razor, a component is a file:

```cshtml
@* Views/Shared/_ProductCard.cshtml *@
@model Product

<article class="card">
    <h2>@Model.Name</h2>
    <p>@Model.Description</p>
    <a href="/products/@Model.Id">Details</a>
</article>
```

```cshtml
<partial name="_ProductCard" model="product" />
```

In FluentHtml, it's a method:

```csharp
Element ProductCard(Product product) =>
    article(_class("card"),
        h2(product.Name),
        p(product.Description),
        a("Details").href($"/products/{product.Id}"));
```

```csharp
ProductCard(product)
```

| | Razor | FluentHtml |
|---|---|---|
| A component is | a `.cshtml` file | a method |
| You pass data as | one model, or `ViewData` | arguments |
| Renaming a component | rename the file, then every string that names it | your editor's Rename |
| A typo in a partial's name | an error when the page runs | a compile error |
| Fits in a one-file app | no | yes |

Razor is the better choice when designers edit the markup, or when you'd rather read HTML files. FluentHtml is for people who'd rather stay in C#.

## Install

For a web app:

```
dotnet add package Codezerg.FluentHtml.AspNetCore
```

It brings the core package with it. In a one-file app, the same package is one line: `#:package Codezerg.FluentHtml.AspNetCore@1.0.0`.

To build HTML anywhere else, such as emails, reports or static sites, use the core package on its own:

```
dotnet add package Codezerg.FluentHtml
```

The core package targets .NET Standard 2.0, so it also runs on .NET Framework, and it has no dependencies. The ASP.NET Core package needs .NET 8 or later, and works with Native AOT.

## Examples

Each example is one file that runs anywhere: copy it, then `dotnet run <name>.cs`. From a clone of this repo, `dotnet run examples/<name>.cs`.

| Example | What it shows |
|---|---|
| [counter.cs](https://github.com/codezerg/FluentHtml/blob/main/examples/counter.cs) | A button that counts clicks |
| [active-search.cs](https://github.com/codezerg/FluentHtml/blob/main/examples/active-search.cs) | A table that filters as you type |
| [click-to-edit.cs](https://github.com/codezerg/FluentHtml/blob/main/examples/click-to-edit.cs) | A contact that turns into a form, and back |
| [infinite-scroll.cs](https://github.com/codezerg/FluentHtml/blob/main/examples/infinite-scroll.cs) | Rows that load as you scroll |

[`demo/`](https://github.com/codezerg/FluentHtml/tree/main/demo/Codezerg.FluentHtml.Demo) is a fuller app, a shopping list with a layout, components, a filter box, and add, toggle and delete. Run it with `dotnet run --project demo/Codezerg.FluentHtml.Demo`.

<img src="https://raw.githubusercontent.com/codezerg/FluentHtml/main/docs/demo.png" width="480" alt="The demo shopping list running in a browser">

## Five rules

Put `using static Codezerg.FluentHtml.Html;` at the top of the file, then:

**1. A tag is a function named like the tag.**

```csharp
div(h1("Hello"), p("Welcome."))        // <div><h1>Hello</h1><p>Welcome.</p></div>
```

**2. A string is text, and it's encoded.**

```csharp
p("Fish & chips")                      // <p>Fish &amp; chips</p>
p("Read the ", a("docs").href("/docs"), ".")   // <p>Read the <a href="/docs">docs</a>.</p>
```

**3. An attribute is its HTML name with `_` in front. Put it first, or chain it after.**

```csharp
a(_href("/"), _class("nav"), "Home")   // up front, like HTML
a("Home").href("/").@class("nav")      // or chained; same result
```

- Classes add up: `_class("btn"), _class("active", isCurrent)` gives `class="btn active"` only when `isCurrent`.
- A null value leaves the attribute out: `_title(maybeNull)`.
- Boolean attributes are bare and take a condition: `_required()`, `_disabled(isLocked)`.
- Numbers need no `ToString()`: `_colspan(2)`, `_maxlength(80)`.
- Data and ARIA: `_data("user-id", "42")`, `_aria("label", "Close")`.

**4. A list is LINQ, or `each`.**

```csharp
ul(users.Select(u => li(u.Name)))                    // a LINQ sequence is a list of children
ul(li("Everyone"), each(users, u => li(u.Name)))     // each sits next to other children
ol(each(steps, (step, i) => li($"{i + 1}. {step}"))) // with an index
```

**5. A condition is `when`, or a plain `?:`. Null is skipped.**

```csharp
nav(
    a("Home").href("/"),
    when(user.IsAdmin, a("Admin").href("/admin")),
    when(user != null, () => span(user.Name)),       // a lambda is built only when true
    user.HasMail ? strong("New mail") : null)
```

That's all of it. The rest is the same five rules applied to more tags.

## Components are functions

A layout is a function that takes the content:

```csharp
static Node Layout(string pageTitle, params Node[] content) =>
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

static Node Home(IEnumerable<Product> products) =>
    Layout("Shop",
        h1("Our products"),
        div(_class("grid"), each(products, ProductCard)));
```

A component can return several elements with `group(...)`. It can even return a set of attributes that the caller drops into any element:

```csharp
static Group PrimaryButton() => group(_class("btn btn-primary"), _type("button"));

button(PrimaryButton(), "Save")   // <button class="btn btn-primary" type="button">Save</button>
```

When a component returns one element, declare it as `Element`, and the caller can still restyle it: `ProductCard(p).@class("featured")`.

## htmx

Every htmx attribute is there, both ways. Values are strings, written exactly as in the htmx docs:

```csharp
input(_type("search"), _name("q"),
    _hx_get("/search"), _hx_trigger("input changed delay:300ms"), _hx_target("#results"))

button("Delete").hx_delete($"/items/{id}").hx_confirm("Sure?").hx_swap("outerHTML swap:200ms")

form(_hx_post("/items"), _hx_on("::after-request", "this.reset()"), ...)
```

`HxSwap` and `HxTrigger` are shortcuts for the plain cases: `_hx_swap(HxSwap.outerHTML)`. `htmx("2.0.4")` is the script tag.

## ASP.NET Core

`RendersHtml()` lets endpoints return pages directly. Anything else, such as `Results.Redirect(...)`, passes through. It works the same with Native AOT and in one-file apps, with nothing to set up:

```csharp
var pages = app.MapGroup("").RendersHtml();

pages.MapGet("/", () => Home(db.Products));
pages.MapGet("/products/{id}", (int id) => ProductPage(db.Find(id)));
```

Elsewhere, including controllers, use `node.ToResult()` or `node.ToResult(404)`.

htmx headers have helpers. A common pattern is to send the whole page for a normal request and only the part that changed for an htmx request:

```csharp
static Node Page(HttpRequest request, string pageTitle, params Node[] content) =>
    request.IsHtmx() ? group(content) : Layout(pageTitle, content);

pages.MapPost("/cart", (HttpRequest request, HttpResponse response) =>
{
    response.HxTrigger("cart-changed");
    return CartSummary(cart);
});
```

- Request: `IsHtmx()`, `IsBoosted()`, `IsHistoryRestore()`, `HtmxTarget()`, `HtmxTrigger()`, `HtmxTriggerName()`, `HtmxCurrentUrl()`, `HtmxPrompt()`.
- Response, chainable: `HxRedirect`, `HxLocation`, `HxRefresh`, `HxPushUrl`, `HxReplaceUrl`, `HxRetarget`, `HxReswap`, `HxReselect`, `HxTrigger`, `HxTriggerAfterSwap`, `HxTriggerAfterSettle`.

## Rendering

```csharp
string html = page.Render();          // compact, exactly as written; same as page.ToString()
page.Render(textWriter);              // into a TextWriter
await page.RenderAsync(textWriter);   // writes asynchronously, such as to a response
string pretty = page.RenderIndented(); // line breaks for reading in a console or a test
```

`RenderIndented()` only breaks lines where browsers ignore whitespace. It never breaks inside text, links or other inline elements, or inside `pre`, `textarea`, `script` or `style`.

## When you need more

| You want | Write |
|---|---|
| HTML you trust, such as an SVG icon or Markdown output | `raw("<svg>…</svg>")` |
| An element this library doesn't have, such as a web component | `tag("sl-button", _attr("variant", "primary"), "Save")` |
| Any attribute | `_attr("x-data", "{ open: false }")`, or `_attr("hx-preserve")` for a bare one |
| Siblings with no wrapper | `group(li("a"), li("b"))` |
| A comment | `comment("cached 5 min")` |
| Children added later | `div().@class("card").content(h2("Title"))` |
| If/else with both sides built lazily | `@if(ok, () => p("Yes"), () => p("No"))` |

## Good to know

- **A parameter can hide a tag.** In `Card(string title)`, `title(...)` means the string. Write `Html.title(...)`, or rename the parameter. Attributes never clash because they start with `_`.
- **Text inside `<script>` and `<style>` is not encoded,** because encoding breaks code. Only a closing `</script>` in the text is neutralised. Never put user input there; put it in a `data-` attribute instead.
- **A LINQ sequence next to other children** needs `each(...)` or `group(...)`. On its own, a sequence is fine: `ul(items.Select(...))`.
- **Two different element types in a lambda's `?:`** need a common type. Give the method a return type of `Node`, as `Page` does above.

## Elements

All current HTML elements, from `a` to `wbr`, including `abbr`, `b`, `bdi`, `cite`, `dfn`, `hgroup`, `i`, `menu`, `optgroup`, `q`, `s`, `search`, `slot`, `svg` and `u`. A few names are C# keywords and take `@`: `@base`, `@object`, `@var`. Void elements such as `img`, `input`, `meta` and `br` take only attributes.

## Credits

The ideas come from two libraries that got this right in other languages: [Giraffe.ViewEngine](https://github.com/giraffe-fsharp/Giraffe.ViewEngine) for F# (one naming rule, with attributes prefixed by `_`) and [gomponents](https://www.gomponents.com/) for Go (attributes and children in one list, `group`, `each`, `when`, conditional classes, htmx helpers).

## License

MIT

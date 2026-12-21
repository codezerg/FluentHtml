# CLAUDE.md

Guidance for Claude Code when working in this repository.

## What this is

Codezerg.FluentHtml builds HTML in plain C#. The pitch is "pages are just functions you can refactor", and the top priority is that it is **pleasant to work with**. It is not sold as "type-safe HTML". When choosing between two designs, pick the one a C# developer would guess without reading docs.

Ideas are borrowed from Giraffe.ViewEngine (F#) and gomponents (Go). See the Credits section of the README.

## Commands

```bash
dotnet build
dotnet test
dotnet run --project demo/Codezerg.FluentHtml.Demo   # htmx shopping list web app
dotnet run examples/counter.cs                       # one-file example apps (.NET 10)
dotnet run -c Release --project perf/Codezerg.FluentHtml.Perf -- bench   # or: load, safety
dotnet pack -c Release
```

## Layout

- `src/Codezerg.FluentHtml/` — the library, netstandard2.0, no dependencies.
  - `Node.cs` — base class. Rendering (`Render`, `RenderAsync`, `RenderIndented`, `ToString`) and the implicit `string` → text node conversion.
  - `Element.cs` — tag, attributes (null value = bare boolean), children. `Add` applies `HtmlAttribute`s, unpacks `Group`s and skips nulls. `class` always merges.
  - `TextNode.cs` (also `RawNode`, `CommentNode`), `Group.cs`, `HtmlAttribute.cs`.
  - `HtmlWriter.cs` — the writer and `HtmlRules` (void, inline, raw-text and whitespace-sensitive tags). Compact output by default; indented mode only breaks lines between block-level children.
  - `Html.cs` — helpers: `text`, `raw`, `comment`, `group`, `each`, `when`, `@if`, `tag`, `_attr`, `_class`, `_data`, `_aria`, `htmx`.
  - `Html.Elements.cs` — one factory per element. Containers have a `params Node[]` and an `IEnumerable<Node>` overload; void elements take `params HtmlAttribute[]`.
  - `Html.Attributes.cs` — attribute nodes, `_name(...)`.
  - `Elements/` — typed element classes with chained, element-specific attribute methods.
  - `Extensions/GlobalAttributeExtensions.cs` — chained attributes for every element (`attr`, `content`, `id`, `@class`...).
  - `Extensions/HtmxExtensions.cs` — htmx attributes both ways (`.hx_x` and `_hx_x`), `HxSwap`, `HxTrigger`.
- `src/Directory.Build.props` — package settings shared by both packages: version, README, icon, XML docs, SourceLink.
- `src/Codezerg.FluentHtml.AspNetCore/` — net8.0, AOT-compatible. `HtmlResult`, `ToResult()`, `RendersHtml()` endpoint filter, htmx request and response header helpers.
  - `HtmlJson.cs` — JSON contracts for every node type. ASP.NET Core's compile-time endpoint generator (Native AOT, `dotnet run app.cs`) asks for one for each endpoint's return type at startup; `RendersHtml()` adds the resolver. A new public node type must be added to `KnownTypes` (a test checks this).
- `tests/` — xUnit on net10.0, with ASP.NET Core's compile-time endpoint generator on, as in AOT apps. `ReadmeTests.cs` holds the README's examples; keep it in step with the README.
- `examples/` — one-file htmx apps (`dotnet run examples/x.cs`). They reference the NuGet package with `#:package`, so users can copy them anywhere. CI rewrites that line to `#:project` before building them all and running the counter, so they test the current source. To try local changes in an example, make the same swap locally.
- `demo/` — ASP.NET Core minimal API app on net10.0. `docs/demo.png` is a screenshot of it.
- `perf/` — BenchmarkDotNet, a Kestrel load test and safety checks.
- `docs/` — images: icon (also the package icon), demo screenshot, GitHub social preview.

## Conventions

- Tags and attributes are lowercase, matching HTML. An attribute node is the HTML name with `_` in front (`_class`, `_for`, `_hx_post`); the chained form drops the `_` and uses `@` for C# keywords (`.@class`, `.@for`).
- Every attribute factory leaves the attribute out for a null value, or for `false` on a boolean attribute.
- Helpers and ASP.NET Core extension methods outside HTML vocabulary use normal C# naming (`IsHtmx`, `HxRedirect`, `ToResult`).
- When adding an element, add it to `Html.Elements.cs` with both overloads, and to `HtmlRules` if it is void, inline or whitespace-sensitive.
- When adding an attribute, add the `_name` node in `Html.Attributes.cs`. Add a chained method only if it is common.
- Every README example must compile; add it to `ReadmeTests.cs`.

## Releasing

1. Set `<Version>` in `src/Directory.Build.props`, and the `#:package Codezerg.FluentHtml.AspNetCore@<version>` lines in `README.md` and `examples/*.cs`.
2. Commit and push, and wait for CI to pass.
3. Publish a GitHub release tagged `v<version>`. `.github/workflows/publish.yml` checks that the tag, version, README and examples agree, runs the tests, packs both packages and pushes them to nuget.org through Trusted Publishing (no API key; the `NUGET_USER` secret holds the nuget.org username).

A version can't be replaced or deleted on nuget.org once pushed, only unlisted.

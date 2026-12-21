using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Demo;

// Every page and every piece of a page is a function. Rename it, move it, pass it data, test it.
public static class Views
{
    public static Node Layout(string pageTitle, params Node[] content) =>
        html(_lang("en"),
            head(
                meta(_charset("utf-8")),
                meta(_name("viewport"), _content("width=device-width, initial-scale=1")),
                title(pageTitle),
                htmx("2.0.4"),
                style(Css)),
            body(
                main(content)));

    public static Node Home(IReadOnlyList<Item> items, string? filter) =>
        Layout("Shopping list",
            h1("Shopping list"),
            AddForm(),
            FilterBox(filter),
            Items(items));

    private static Element AddForm() =>
        form(_hx_post("/items"), _hx_target("#items"), _hx_swap(HxSwap.outerHTML), _hx_on("::after-request", "this.reset()"),
            input(_name("name"), _placeholder("Milk, bread…"), _required(), _autofocus()),
            button(_type("submit"), "Add"));

    private static Element FilterBox(string? filter) =>
        input(_type("search"), _name("q"), _value(filter), _placeholder("Filter"),
            _hx_get("/"), _hx_trigger("input changed delay:200ms, search"), _hx_target("#items"), _hx_swap(HxSwap.outerHTML), _hx_push_url());

    // Children inherit hx-target and hx-swap, so every button below replaces this list.
    public static Element Items(IReadOnlyList<Item> items) =>
        ul(_id("items"), _hx_target("this"), _hx_swap(HxSwap.outerHTML),
            each(items, ItemRow),
            when(items.Count == 0, () => li(_class("empty"), "Nothing here.")));

    private static Node ItemRow(Item item) =>
        li(_class("done", item.Done),
            label(
                input(_type("checkbox"), _checked(item.Done), _hx_post($"/items/{item.Id}/toggle")),
                span(item.Name)),
            button(_hx_delete($"/items/{item.Id}"), _aria("label", $"Remove {item.Name}"), "×"));

    private const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 32rem; margin: 3rem auto; padding: 0 1rem; }
        form, input[type=search] { display: flex; gap: .5rem; margin-bottom: 1rem; width: 100%; box-sizing: border-box; }
        form input { flex: 1; }
        input, button { font: inherit; padding: .4rem .6rem; }
        ul { list-style: none; padding: 0; }
        li { display: flex; justify-content: space-between; align-items: center; padding: .4rem 0; border-bottom: 1px solid #eee; }
        label { display: flex; align-items: center; gap: .5rem; }
        li.done span { text-decoration: line-through; color: #999; }
        li.empty { color: #999; }
        li button { border: none; background: none; cursor: pointer; color: #c00; }
        """;
}

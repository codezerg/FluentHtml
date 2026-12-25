using Xunit;
using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Tests;

public class TextTests
{
    [Fact]
    public void A_string_is_text() =>
        Assert.Equal("<p>Hi &amp; bye</p>", p("Hi & bye").Render());

    [Fact]
    public void Text_is_encoded() =>
        Assert.Equal("<p>&lt;script&gt;alert('x')&lt;/script&gt;</p>", p("<script>alert('x')</script>").Render());

    [Fact]
    public void Non_ascii_text_stays_readable() =>
        Assert.Equal("<p>Café — 5 €</p>", p("Café — 5 €").Render());

    [Fact]
    public void Raw_html_is_not_encoded() =>
        Assert.Equal("<div><svg></svg></div>", div(raw("<svg></svg>")).Render());

    [Theory]
    [InlineData("cached 5 min", "<!-- cached 5 min -->")]
    [InlineData("a --> b", "<!-- a - -> b -->")]
    [InlineData("a ---> <script>alert(1)</script>", "<!-- a - - -> &lt;script>alert(1)&lt;/script> -->")]
    [InlineData("a --!> b", "<!-- a - -!> b -->")]
    [InlineData("</noscript><img src=x onerror=alert(1)>", "<!-- &lt;/noscript>&lt;img src=x onerror=alert(1)> -->")]
    [InlineData("a-", "<!-- a- -->")]
    [InlineData(null, "<!--  -->")]
    public void Comment_cannot_be_broken_out_of(string text, string expected) =>
        Assert.Equal(expected, comment(text).Render());

    [Fact]
    public void Script_content_is_not_encoded() =>
        Assert.Equal("<script>if (a < b && c) {}</script>", script("if (a < b && c) {}").Render());

    [Fact]
    public void Script_content_cannot_close_the_tag() =>
        Assert.Equal("<script>var s = \"<\\/script><b>\";</script>", script("var s = \"</script><b>\";").Render());

    [Fact]
    public void Style_content_is_not_encoded() =>
        Assert.Equal("<style>a > b { color: red }</style>", style("a > b { color: red }").Render());
}

public class WhitespaceTests
{
    [Fact]
    public void Output_is_exactly_as_written() =>
        Assert.Equal("<p>Read the <a href=\"/docs\">docs</a>.</p>", p("Read the ", a("docs").href("/docs"), ".").Render());

    [Fact]
    public void A_space_between_elements_is_kept() =>
        Assert.Equal("<p><strong>A</strong> <em>B</em></p>", p(strong("A"), " ", em("B")).Render());

    [Fact]
    public void Indented_output_breaks_lines_only_between_blocks()
    {
        var html = div(h1("Title"), p("Read the ", a("docs").href("/docs"), "."), pre(code("a\n  b"))).RenderIndented();

        Assert.Equal(
            "<div>\n" +
            "  <h1>Title</h1>\n" +
            "  <p>Read the <a href=\"/docs\">docs</a>.</p>\n" +
            "  <pre><code>a\n  b</code></pre>\n" +
            "</div>",
            html);
    }
}

public class AttributeTests
{
    [Fact]
    public void Attributes_go_up_front_with_an_underscore() =>
        Assert.Equal("<div class=\"card\" id=\"main\">Hi</div>", div(_class("card"), _id("main"), "Hi").Render());

    [Fact]
    public void Attributes_can_sit_anywhere_in_the_list() =>
        Assert.Equal("<div id=\"main\">Hi</div>", div("Hi", _id("main")).Render());

    [Fact]
    public void Attributes_can_be_chained() =>
        Assert.Equal("<a href=\"/docs\" target=\"_blank\">Docs</a>", a("Docs").href("/docs").target("_blank").Render());

    [Fact]
    public void Classes_add_up() =>
        Assert.Equal("<div class=\"card wide\"></div>", div(_class("card")).@class("wide").@class("card").Render());

    [Fact]
    public void A_class_can_depend_on_a_condition()
    {
        Assert.Equal("<a class=\"nav\">Home</a>", a(_class("nav"), _class("active", false), "Home").Render());
        Assert.Equal("<a class=\"nav active\">Home</a>", a("Home").@class("nav").@class("active", true).Render());
    }

    [Fact]
    public void A_null_value_leaves_the_attribute_out()
    {
        Assert.Equal("<a>x</a>", a(_href(null), "x").Render());
        Assert.Equal("<a>x</a>", a("x").href("/old").href(null).Render());
    }

    [Fact]
    public void Boolean_attributes_are_bare()
    {
        Assert.Equal("<input required>", input(_required(), _disabled(false)).Render());
        Assert.Equal("<input type=\"checkbox\" checked>", input().type("checkbox").@checked().Render());
        Assert.Equal("<input>", input().required().required(false).Render());
    }

    [Fact]
    public void Attribute_values_are_encoded() =>
        Assert.Equal("<div title=\"say &quot;hi&quot; &amp; go\"></div>", div(_title("say \"hi\" & go")).Render());

    [Fact]
    public void Data_and_aria_attributes() =>
        Assert.Equal("<button data-user-id=\"5\" aria-label=\"Close\">x</button>", button(_data("user-id", "5"), _aria("label", "Close"), "x").Render());

    [Fact]
    public void Numbers_need_no_ToString() =>
        Assert.Equal("<td colspan=\"2\">x</td>", td(_colspan(2), "x").Render());

    [Fact]
    public void Any_tag_and_any_attribute() =>
        Assert.Equal("<sl-button variant=\"primary\" pill>Save</sl-button>", tag("sl-button", _attr("variant", "primary"), _attr("pill"), "Save").Render());
}

public class ElementTests
{
    [Fact]
    public void Void_elements_have_no_closing_tag() =>
        Assert.Equal("<div><img src=\"a.png\" alt=\"A\"><br></div>", div(img(_src("a.png"), _alt("A")), br()).Render());

    [Fact]
    public void Html_adds_the_doctype() =>
        Assert.Equal("<!DOCTYPE html>\n<html lang=\"en\"><body></body></html>", html(_lang("en"), body()).Render());

    [Fact]
    public void Textarea_takes_its_value_as_content() =>
        Assert.Equal("<textarea name=\"bio\">Hello</textarea>", textarea(_name("bio"), "Hello").Render());

    [Fact]
    public void Elements_missing_before_now_exist()
    {
        Assert.Equal("<abbr title=\"HyperText\">HTML</abbr>", abbr(_title("HyperText"), "HTML").Render());
        Assert.Equal("<select><optgroup label=\"Fruit\"><option value=\"1\">Apple</option></optgroup></select>",
            select(optgroup(_label("Fruit"), option(_value("1"), "Apple"))).Render());
        Assert.Equal("<p><b>b</b><i>i</i><u>u</u><s>s</s><q>q</q><cite>c</cite><dfn>d</dfn></p>",
            p(b("b"), i("i"), u("u"), s("s"), q("q"), cite("c"), dfn("d")).Render());
        Assert.Equal("<menu><li>x</li></menu>", menu(li("x")).Render());
        Assert.Equal("<search><form></form></search>", search(form()).Render());
        Assert.Equal("<hgroup><h1>T</h1></hgroup>", hgroup(h1("T")).Render());
        Assert.Equal("<svg></svg>", svg().Render());
        Assert.Equal("<slot></slot>", slot().Render());
    }

    [Fact]
    public void ToString_renders() =>
        Assert.Equal("<p>x</p>", p("x").ToString());

    [Fact]
    public void Absurdly_deep_trees_throw_instead_of_crashing_the_process()
    {
        Node node = "x";
        for (int n = 0; n < 100_000; n++)
            node = div(node);

        // A fixed 1 MB stack, the Windows default, so the test means the same on every OS (Linux threads get 8 MB).
        Exception thrown = null;
        var thread = new Thread(() =>
        {
            try { node.Render(); }
            catch (Exception e) { thrown = e; }
        }, maxStackSize: 1024 * 1024);
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
    }

    [Fact]
    public void A_shared_tree_renders_the_same_on_many_threads()
    {
        var page = html(body(ul(Enumerable.Range(0, 200).Select(n => li(_class("item"), $"Item {n} & more")))));
        var expected = page.Render();

        var results = new bool[500];
        Parallel.For(0, results.Length, n => results[n] = page.Render() == expected);

        Assert.All(results, Assert.True);
    }
}

public class ListAndConditionTests
{
    private static readonly string[] Fruits = { "Apple", "Pear" };

    [Fact]
    public void A_linq_sequence_is_a_list_of_children() =>
        Assert.Equal("<ul><li>Apple</li><li>Pear</li></ul>", ul(Fruits.Select(f => li(f))).Render());

    [Fact]
    public void Each_sits_next_to_other_children() =>
        Assert.Equal("<ul><li>First</li><li>Apple</li><li>Pear</li></ul>", ul(li("First"), each(Fruits, f => li(f))).Render());

    [Fact]
    public void Each_with_index() =>
        Assert.Equal("<ol><li>1. Apple</li><li>2. Pear</li></ol>", ol(each(Fruits, (f, n) => li($"{n + 1}. {f}"))).Render());

    [Fact]
    public void Each_of_null_is_nothing() =>
        Assert.Equal("<ul></ul>", ul(each((string[])null, f => li(f))).Render());

    [Fact]
    public void When_adds_a_node_only_if_true() =>
        Assert.Equal("<p>a<strong>c</strong></p>", p("a", when(false, "b"), when(true, strong("c"))).Render());

    [Fact]
    public void When_with_a_lambda_does_not_build_the_node_if_false()
    {
        string name = null;
        Assert.Equal("<div></div>", div(when(name != null, () => p(name.ToUpper()))).Render());
    }

    [Fact]
    public void When_works_for_attributes() =>
        Assert.Equal("<input disabled>", input(when(true, _disabled())).Render());

    [Fact]
    public void A_plain_ternary_works()
    {
        bool isAdmin = false;
        Assert.Equal("<div><span>Guest</span></div>", div(isAdmin ? a("Admin") : span("Guest")).Render());
        Assert.Equal("<div></div>", div(isAdmin ? a("Admin") : null).Render());
    }

    [Fact]
    public void If_chooses_one_of_two() =>
        Assert.Equal("<p>no</p>", @if(false, () => p("yes"), () => p("no")).Render());

    [Fact]
    public void A_group_has_no_wrapper() =>
        Assert.Equal("<li>x</li><li>y</li>", group(li("x"), li("y")).Render());

    [Fact]
    public void A_group_can_carry_attributes()
    {
        static Group PrimaryButton() => group(_class("btn btn-primary"), _type("button"));

        Assert.Equal("<button class=\"btn btn-primary\" type=\"button\">Save</button>", button(PrimaryButton(), "Save").Render());
    }
}

public class ComponentTests
{
    private record Product(int Id, string Name, decimal Price);

    private static Element Card(Product product) =>
        article(_class("card"),
            h2(product.Name),
            p(product.Price.ToString("0.00")),
            a("Details").href($"/products/{product.Id}"));

    private static Node Layout(string pageTitle, params Node[] content) =>
        html(_lang("en"),
            head(title(pageTitle)),
            body(main(content)));

    [Fact]
    public void Pages_are_functions() =>
        Assert.Equal(
            "<!DOCTYPE html>\n<html lang=\"en\"><head><title>Shop</title></head><body><main>" +
            "<article class=\"card\"><h2>Tea</h2><p>4.50</p><a href=\"/products/1\">Details</a></article>" +
            "</main></body></html>",
            Layout("Shop", Card(new Product(1, "Tea", 4.5m))).Render());

    [Fact]
    public void A_component_can_be_restyled_by_the_caller() =>
        Assert.Equal("<article class=\"card featured\"><h2>Tea</h2><p>4.50</p><a href=\"/products/1\">Details</a></article>",
            Card(new Product(1, "Tea", 4.5m)).@class("featured").Render());
}

public class HtmxTests
{
    [Fact]
    public void Htmx_attributes_up_front() =>
        Assert.Equal("<button hx-post=\"/cart\" hx-target=\"#cart\" hx-swap=\"outerHTML\">Add</button>",
            button(_hx_post("/cart"), _hx_target("#cart"), _hx_swap(HxSwap.outerHTML), "Add").Render());

    [Fact]
    public void Htmx_attributes_chained() =>
        Assert.Equal("<input name=\"q\" hx-get=\"/search\" hx-trigger=\"keyup changed delay:300ms\">",
            input().name("q").hx_get("/search").hx_trigger("keyup changed delay:300ms").Render());

    [Fact]
    public void Swap_keeps_the_case_htmx_needs() =>
        Assert.Equal("<div hx-swap=\"innerHTML\"></div>", div().hx_swap(HxSwap.innerHTML).Render());

    [Fact]
    public void Hx_on_takes_event_names_as_the_htmx_docs_write_them()
    {
        Assert.Equal("<button hx-on:click=\"go()\"></button>", button(_hx_on("click", "go()")).Render());
        Assert.Equal("<form hx-on::after-request=\"this.reset()\"></form>", form(_hx_on("::after-request", "this.reset()")).Render());
        Assert.Equal("<form hx-on::after-request=\"this.reset()\"></form>", form().hx_on(":after-request", "this.reset()").Render());
    }

    [Fact]
    public void Htmx_script() =>
        Assert.Equal("<script src=\"https://unpkg.com/htmx.org@2.0.4\"></script>", htmx("2.0.4").Render());
}

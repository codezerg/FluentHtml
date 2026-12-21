using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Codezerg.FluentHtml;

/// <summary>
/// Everything in one place. Add <c>using static Codezerg.FluentHtml.Html;</c> and write
/// <c>div(_class("card"), h2("Title"), p("Text"))</c>.
/// Tags are their HTML names; attributes are their HTML names with <c>_</c> in front.
/// </summary>
public static partial class Html
{
    // Text and raw HTML

    /// <summary>Text, HTML-encoded. A plain string does the same: <c>p("Hi")</c> equals <c>p(text("Hi"))</c>.</summary>
    public static TextNode text(string content) => new TextNode(content);

    /// <summary>HTML written as-is, not encoded. Only for HTML you trust: an SVG icon, Markdown output, a snippet.</summary>
    public static RawNode raw(string html) => new RawNode(html);

    /// <summary>An HTML comment: <c>&lt;!-- text --&gt;</c>.</summary>
    public static CommentNode comment(string text) => new CommentNode(text);

    // Grouping, lists and conditions

    /// <summary>Several nodes with no wrapper element. Handy for a component that returns siblings.</summary>
    public static Group group(params Node[] children) => new Group(children);

    /// <summary>Several nodes with no wrapper element.</summary>
    public static Group group(IEnumerable<Node> children) => new Group(children);

    /// <summary>One node per item: <c>ul(each(users, u => li(u.Name)))</c>. Sits next to other children. A null list gives nothing.</summary>
    public static Group each<T>(IEnumerable<T> items, Func<T, Node> render)
    {
        var nodes = new List<Node>();
        if (items != null && render != null)
        {
            foreach (var item in items)
                nodes.Add(render(item));
        }
        return new Group(nodes);
    }

    /// <summary>One node per item, with its index from 0: <c>each(steps, (s, i) => li($"{i + 1}. {s}"))</c>.</summary>
    public static Group each<T>(IEnumerable<T> items, Func<T, int, Node> render)
    {
        var nodes = new List<Node>();
        if (items != null && render != null)
        {
            int index = 0;
            foreach (var item in items)
                nodes.Add(render(item, index++));
        }
        return new Group(nodes);
    }

    /// <summary>The node when the condition is true, otherwise nothing: <c>when(isAdmin, a("Admin").href("/admin"))</c>. Works for attributes too.</summary>
    public static T when<T>(bool condition, T node) where T : Node => condition ? node : null;

    /// <summary>The text when the condition is true, otherwise nothing.</summary>
    public static Node when(bool condition, string text) => condition ? new TextNode(text) : null;

    /// <summary>
    /// Builds the node only when the condition is true. Use it when building would fail otherwise:
    /// <c>when(user != null, () => p(user.Name))</c>.
    /// </summary>
    public static T when<T>(bool condition, Func<T> build) where T : Node => condition && build != null ? build() : null;

    /// <summary>One of two nodes, built only when chosen. A plain <c>condition ? a : b</c> works as well.</summary>
    public static Node @if(bool condition, Func<Node> then, Func<Node> otherwise = null) => condition ? then?.Invoke() : otherwise?.Invoke();

    // Custom elements and attributes

    /// <summary>Any element by name, such as a web component: <c>tag("sl-button", _attr("variant", "primary"), "Save")</c>.</summary>
    public static Element tag(string name, params Node[] children) => Build(new Element(name), children);

    /// <summary>Any element by name.</summary>
    public static Element tag(string name, IEnumerable<Node> children) => Build(new Element(name), children);

    /// <summary>Any attribute by name: <c>_attr("x-data", "{ open: false }")</c>. A null value leaves it out.</summary>
    public static HtmlAttribute _attr(string name, string value) => Attr(name, value);

    /// <summary>A bare boolean attribute by name: <c>_attr("hx-preserve")</c>.</summary>
    public static HtmlAttribute _attr(string name) => new HtmlAttribute(name);

    /// <summary>A bare boolean attribute, present only when <paramref name="on"/> is true.</summary>
    public static HtmlAttribute _attr(string name, bool on) => Flag(name, on);

    /// <summary>CSS classes. Several <c>_class</c> on one element add up.</summary>
    public static HtmlAttribute _class(string value) => Attr("class", value);

    /// <summary>A CSS class, added only when <paramref name="when"/> is true: <c>_class("active", isCurrent)</c>.</summary>
    public static HtmlAttribute _class(string value, bool when) => when ? Attr("class", value) : null;

    /// <summary>A data attribute: <c>_data("user-id", "42")</c> gives <c>data-user-id="42"</c>.</summary>
    public static HtmlAttribute _data(string name, string value) => Attr("data-" + name, value);

    /// <summary>An ARIA attribute: <c>_aria("label", "Close")</c> gives <c>aria-label="Close"</c>.</summary>
    public static HtmlAttribute _aria(string name, string value) => Attr("aria-" + name, value);

    // Scripts

    /// <summary>The htmx script tag from unpkg. Pass a version to pin it: <c>htmx("2.0.4")</c>.</summary>
    public static HTMLScriptElement htmx(string version = null)
    {
        var src = "https://unpkg.com/htmx.org";
        if (!string.IsNullOrEmpty(version))
            src += "@" + version;
        return script(_src(src));
    }

    // Plumbing

    private static T Build<T>(T element, Node[] children) where T : Element
    {
        if (children != null)
        {
            for (int i = 0; i < children.Length; i++)
                element.Add(children[i]);
        }
        return element;
    }

    private static T Build<T>(T element, IEnumerable<Node> children) where T : Element
    {
        if (children != null)
        {
            foreach (var child in children)
                element.Add(child);
        }
        return element;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal static HtmlAttribute Attr(string name, string value) => value == null ? null : new HtmlAttribute(name, value);

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal static HtmlAttribute Flag(string name, bool on) => on ? new HtmlAttribute(name) : null;
}

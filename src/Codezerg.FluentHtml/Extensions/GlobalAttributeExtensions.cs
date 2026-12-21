using System.Collections.Generic;

namespace Codezerg.FluentHtml;

/// <summary>
/// Attributes you chain after an element: <c>a("Docs").href("/docs").@class("link")</c>.
/// Each returns the same element, so chains keep going. A null value removes the attribute.
/// </summary>
public static class GlobalAttributeExtensions
{
    // Any attribute

    /// <summary>Sets any attribute. A null value removes it. <c>class</c> adds to the classes already there.</summary>
    public static T attr<T>(this T element, string name, string value) where T : Element
    {
        if (value == null)
            element.RemoveAttribute(name);
        else
            element.SetAttribute(name, value);
        return element;
    }

    /// <summary>Sets a bare boolean attribute: <c>.attr("hx-preserve")</c>.</summary>
    public static T attr<T>(this T element, string name) where T : Element
    {
        element.SetAttribute(name, null);
        return element;
    }

    /// <summary>Sets a bare boolean attribute when <paramref name="on"/> is true, removes it when false.</summary>
    public static T attr<T>(this T element, string name, bool on) where T : Element
    {
        if (on)
            element.SetAttribute(name, null);
        else
            element.RemoveAttribute(name);
        return element;
    }

    // Children

    /// <summary>Adds children after the element is made: <c>div().@class("card").content(h2("Title"))</c>.</summary>
    public static T content<T>(this T element, params Node[] children) where T : Element => element.content((IEnumerable<Node>)children);

    /// <summary>Adds children after the element is made.</summary>
    public static T content<T>(this T element, IEnumerable<Node> children) where T : Element
    {
        if (children != null)
        {
            foreach (var child in children)
                element.Add(child);
        }
        return element;
    }

    /// <summary>Adds text, HTML-encoded.</summary>
    public static T text<T>(this T element, string content) where T : Element
    {
        if (!string.IsNullOrEmpty(content))
            element.Add(new TextNode(content));
        return element;
    }

    // Core attributes

    public static T id<T>(this T element, string value) where T : Element => element.attr("id", value);

    /// <summary>Adds CSS classes. Calling it again adds more; it never replaces.</summary>
    public static T @class<T>(this T element, string value) where T : Element => element.attr("class", value);

    /// <summary>Adds a CSS class only when <paramref name="when"/> is true: <c>.@class("active", isCurrent)</c>.</summary>
    public static T @class<T>(this T element, string value, bool when) where T : Element => when ? element.attr("class", value) : element;

    public static T style<T>(this T element, string value) where T : Element => element.attr("style", value);

    public static T title<T>(this T element, string value) where T : Element => element.attr("title", value);

    public static T lang<T>(this T element, string value) where T : Element => element.attr("lang", value);

    public static T dir<T>(this T element, string value) where T : Element => element.attr("dir", value);

    public static T tabindex<T>(this T element, int value) where T : Element => element.attr("tabindex", value.ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static T tabindex<T>(this T element, string value) where T : Element => element.attr("tabindex", value);

    public static T hidden<T>(this T element, bool on = true) where T : Element => element.attr("hidden", on);

    public static T inert<T>(this T element, bool on = true) where T : Element => element.attr("inert", on);

    public static T contenteditable<T>(this T element, string value = "true") where T : Element => element.attr("contenteditable", value);

    public static T draggable<T>(this T element, string value = "true") where T : Element => element.attr("draggable", value);

    public static T spellcheck<T>(this T element, string value = "true") where T : Element => element.attr("spellcheck", value);

    public static T popover<T>(this T element, string value = "auto") where T : Element => element.attr("popover", value);

    // Data and accessibility

    /// <summary><c>.data("user-id", "42")</c> gives <c>data-user-id="42"</c>.</summary>
    public static T data<T>(this T element, string name, string value) where T : Element => element.attr("data-" + name, value);

    /// <summary><c>.aria("label", "Close")</c> gives <c>aria-label="Close"</c>.</summary>
    public static T aria<T>(this T element, string name, string value) where T : Element => element.attr("aria-" + name, value);

    public static T role<T>(this T element, string value) where T : Element => element.attr("role", value);

    public static T arialabel<T>(this T element, string value) where T : Element => element.attr("aria-label", value);

    public static T ariadescribedby<T>(this T element, string value) where T : Element => element.attr("aria-describedby", value);

    public static T ariahidden<T>(this T element, string value) where T : Element => element.attr("aria-hidden", value);

    // Events (inline JavaScript)

    public static T onclick<T>(this T element, string value) where T : Element => element.attr("onclick", value);

    public static T onchange<T>(this T element, string value) where T : Element => element.attr("onchange", value);

    public static T oninput<T>(this T element, string value) where T : Element => element.attr("oninput", value);

    public static T onsubmit<T>(this T element, string value) where T : Element => element.attr("onsubmit", value);

    public static T onfocus<T>(this T element, string value) where T : Element => element.attr("onfocus", value);

    public static T onblur<T>(this T element, string value) where T : Element => element.attr("onblur", value);
}

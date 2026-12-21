namespace Codezerg.FluentHtml;

/// <summary>
/// An attribute you pass in the children list, like <c>div(_class("card"), "Hello")</c>.
/// It lands on the element it is passed to, wherever it sits in the list. A null value means a bare
/// boolean attribute, such as <c>required</c>.
/// </summary>
public sealed class HtmlAttribute : Node
{
    public HtmlAttribute(string name, string value = null)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; }

    /// <summary>The value, or null for a bare boolean attribute.</summary>
    public string Value { get; }

    /// <summary>An attribute has nothing to write on its own; it is written as part of its element's start tag.</summary>
    public override void WriteTo(HtmlWriter writer)
    {
    }

    internal void ApplyTo(Element element) => element.SetAttribute(Name, Value);
}

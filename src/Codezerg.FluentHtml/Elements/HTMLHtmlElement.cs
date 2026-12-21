namespace Codezerg.FluentHtml;

/// <summary>The <c>&lt;html&gt;</c> element. It writes <c>&lt;!DOCTYPE html&gt;</c> before itself, so a page is always a valid document.</summary>
public class HTMLHtmlElement : Element
{
    public HTMLHtmlElement() : base("html")
    {
    }

    public override void WriteTo(HtmlWriter writer)
    {
        writer.WriteDoctype();
        base.WriteTo(writer);
    }
}

public static class HTMLHtmlElementExtensions
{
    public static HTMLHtmlElement version(this HTMLHtmlElement element, string value) => element.attr("version", value);
    public static HTMLHtmlElement xmlns(this HTMLHtmlElement element, string value) => element.attr("xmlns", value);
}

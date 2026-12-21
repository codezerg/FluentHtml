namespace Codezerg.FluentHtml;

public class HTMLOptGroupElement : Element
{
    public HTMLOptGroupElement() : base("optgroup")
    {
    }
}

public static class HTMLOptGroupElementExtensions
{
    public static HTMLOptGroupElement label(this HTMLOptGroupElement element, string value) => element.attr("label", value);
    public static HTMLOptGroupElement disabled(this HTMLOptGroupElement element, bool value = true) => element.attr("disabled", value);
}

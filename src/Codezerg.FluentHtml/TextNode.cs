namespace Codezerg.FluentHtml;

/// <summary>Text. It is HTML-encoded when rendered, so user input is safe.</summary>
public sealed class TextNode : Node
{
    public TextNode(string text)
    {
        Text = text ?? string.Empty;
    }

    public string Text { get; }

    public override void WriteTo(HtmlWriter writer) => writer.WriteText(Text);
}

/// <summary>HTML written as-is, without encoding. Only for HTML you trust: an SVG icon, Markdown output, a snippet.</summary>
public sealed class RawNode : Node
{
    public RawNode(string html)
    {
        Html = html ?? string.Empty;
    }

    public string Html { get; }

    public override void WriteTo(HtmlWriter writer) => writer.WriteRaw(Html);
}

/// <summary>An HTML comment: <c>&lt;!-- text --&gt;</c>.</summary>
public sealed class CommentNode : Node
{
    public CommentNode(string text)
    {
        Text = text ?? string.Empty;
    }

    public string Text { get; }

    public override void WriteTo(HtmlWriter writer) => writer.WriteComment(Text);
}

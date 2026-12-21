using System.IO;
using System.Threading.Tasks;

namespace Codezerg.FluentHtml;

/// <summary>
/// Anything that renders to HTML: elements, text, raw HTML, comments, groups and attributes.
/// A string converts to a text node by itself, so <c>p("Hello")</c> just works.
/// </summary>
public abstract class Node
{
    /// <summary>Writes this node. Override it to make your own node type.</summary>
    public abstract void WriteTo(HtmlWriter writer);

    /// <summary>Renders to compact HTML, exactly as written. An <c>html</c> element adds <c>&lt;!DOCTYPE html&gt;</c>.</summary>
    public string Render()
    {
        using var output = new StringWriter();
        Render(output);
        return output.ToString();
    }

    /// <summary>Renders to compact HTML into <paramref name="output"/>.</summary>
    public void Render(TextWriter output) => WriteTo(new HtmlWriter(output));

    /// <summary>Renders, then writes the result to <paramref name="output"/> asynchronously, such as an HTTP response.</summary>
    public async Task RenderAsync(TextWriter output)
    {
        await output.WriteAsync(Render()).ConfigureAwait(false);
        await output.FlushAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Renders with line breaks and indentation, for reading in a console or a test.
    /// Breaks only go where browsers ignore whitespace: never inside text, <c>pre</c>, <c>textarea</c>, <c>script</c> or <c>style</c>.
    /// </summary>
    public string RenderIndented()
    {
        using var output = new StringWriter();
        WriteTo(new HtmlWriter(output, indented: true));
        return output.ToString();
    }

    /// <summary>Same as <see cref="Render()"/>.</summary>
    public override string ToString() => Render();

    /// <summary>Lets a string stand for a text node: <c>h1("Welcome")</c>. The text is HTML-encoded.</summary>
    public static implicit operator Node(string text) => text == null ? null : new TextNode(text);
}

using System;
using System.Collections.Generic;
using System.IO;

namespace Codezerg.FluentHtml;

/// <summary>
/// Writes HTML to a <see cref="TextWriter"/>. Nodes call it from <see cref="Node.WriteTo"/>;
/// you only need it when you write your own <see cref="Node"/> type.
/// </summary>
public sealed class HtmlWriter
{
    private readonly TextWriter _out;
    private readonly Stack<string> _open = new Stack<string>();
    private char[] _buffer;

    public HtmlWriter(TextWriter output, bool indented = false)
    {
        _out = output ?? throw new ArgumentNullException(nameof(output));
        Indented = indented;
    }

    /// <summary>True when output is indented for reading. Indentation is only added where browsers ignore whitespace.</summary>
    public bool Indented { get; }

    /// <summary>How many elements are open around the current position.</summary>
    public int Depth => _open.Count;

    /// <summary>Writes <c>&lt;name attr="value" flag&gt;</c>. An attribute whose value is null is written bare.</summary>
    public void WriteStartTag(string name, IEnumerable<KeyValuePair<string, string>> attributes = null)
    {
        _out.Write('<');
        _out.Write(name);
        if (attributes != null)
        {
            foreach (var attribute in attributes)
                WriteAttribute(attribute.Key, attribute.Value);
        }
        CloseStartTag(name);
    }

    /// <summary>Writes <c>&lt;name attr="value" flag&gt;</c>, enumerating the dictionary without allocating.</summary>
    public void WriteStartTag(string name, Dictionary<string, string> attributes)
    {
        _out.Write('<');
        _out.Write(name);
        if (attributes != null)
        {
            foreach (var attribute in attributes)
                WriteAttribute(attribute.Key, attribute.Value);
        }
        CloseStartTag(name);
    }

    private void WriteAttribute(string name, string value)
    {
        _out.Write(' ');
        _out.Write(name);
        if (value != null)
        {
            _out.Write("=\"");
            WriteEscaped(value, inAttribute: true);
            _out.Write('"');
        }
    }

    private void CloseStartTag(string name)
    {
        _out.Write('>');
        if (!HtmlRules.IsVoid(name))
            _open.Push(name);
    }

    /// <summary>Writes <c>&lt;/name&gt;</c>. Does nothing for void elements such as <c>br</c> and <c>img</c>.</summary>
    public void WriteEndTag(string name)
    {
        if (HtmlRules.IsVoid(name))
            return;

        if (_open.Count > 0)
            _open.Pop();

        _out.Write("</");
        _out.Write(name);
        _out.Write('>');
    }

    /// <summary>
    /// Writes text. It is HTML-encoded, except inside <c>&lt;script&gt;</c> and <c>&lt;style&gt;</c>,
    /// where encoding would break the code; there only a closing tag in the text is neutralised.
    /// </summary>
    public void WriteText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (_open.Count > 0 && HtmlRules.IsRawText(_open.Peek()))
            WriteRawTextContent(text, _open.Peek());
        else
            WriteEscaped(text, inAttribute: false);
    }

    /// <summary>Writes HTML as-is, without encoding.</summary>
    public void WriteRaw(string html)
    {
        if (!string.IsNullOrEmpty(html))
            _out.Write(html);
    }

    /// <summary>Writes <c>&lt;!-- text --&gt;</c>. Nothing in the text can end the comment.</summary>
    public void WriteComment(string text)
    {
        _out.Write("<!-- ");

        // "--" could end the comment, so each dash after a dash gets a space in front. "<" is encoded because browsers
        // see no comment inside a <noscript>, only text up to "</noscript>".
        char previous = ' ';
        foreach (char c in text ?? string.Empty)
        {
            if (c == '-' && previous == '-')
                _out.Write(' ');

            if (c == '<')
                _out.Write("&lt;");
            else
                _out.Write(c);

            previous = c;
        }

        _out.Write(" -->");
    }

    public void WriteDoctype()
    {
        _out.Write("<!DOCTYPE html>");
        _out.Write('\n');
    }

    /// <summary>Writes a line break and the indentation for <paramref name="level"/>. Only call it when <see cref="Indented"/> is true.</summary>
    public void WriteLineBreak(int level)
    {
        _out.Write('\n');
        for (int i = 0; i < level; i++)
            _out.Write("  ");
    }

    private void WriteEscaped(string value, bool inAttribute)
    {
        int start = 0;
        for (int i = 0; i < value.Length; i++)
        {
            string entity;
            switch (value[i])
            {
                case '&': entity = "&amp;"; break;
                case '<': entity = "&lt;"; break;
                case '>': entity = "&gt;"; break;
                case '"' when inAttribute: entity = "&quot;"; break;
                default: continue;
            }

            WriteSegment(value, start, i - start);
            _out.Write(entity);
            start = i + 1;
        }

        if (start == 0)
            _out.Write(value);
        else
            WriteSegment(value, start, value.Length - start);
    }

    // Writes part of a string through a reused buffer, so escaping allocates nothing per segment.
    private void WriteSegment(string value, int start, int length)
    {
        if (length <= 0)
            return;

        if (_buffer == null || _buffer.Length < length)
            _buffer = new char[Math.Max(length, 256)];
        value.CopyTo(start, _buffer, 0, length);
        _out.Write(_buffer, 0, length);
    }

    // Inside <script> and <style> the browser does not decode entities, so text is written as-is.
    // The one thing that can break out is the closing tag itself: "</script" becomes "<\/script".
    private void WriteRawTextContent(string text, string tagName)
    {
        int start = 0;
        int index;
        while ((index = text.IndexOf("</", start, StringComparison.Ordinal)) >= 0)
        {
            bool closesTag = index + 2 + tagName.Length <= text.Length
                && string.Compare(text, index + 2, tagName, 0, tagName.Length, StringComparison.OrdinalIgnoreCase) == 0;

            _out.Write(text.Substring(start, index - start));
            _out.Write(closesTag ? "<\\/" : "</");
            start = index + 2;
        }

        _out.Write(text.Substring(start));
    }
}

internal static class HtmlRules
{
    private static readonly HashSet<string> Void = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr",
        "param", // obsolete, but still void
    };

    private static readonly HashSet<string> RawText = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "script", "style",
    };

    // Elements whose content must not get extra whitespace.
    private static readonly HashSet<string> WhitespaceSensitive = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "pre", "textarea", "script", "style", "title", "option",
    };

    // Elements that sit inside a line of text, where a line break would show as a space.
    private static readonly HashSet<string> Inline = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "a", "abbr", "audio", "b", "bdi", "bdo", "br", "button", "canvas", "cite", "code", "data", "del", "dfn", "em",
        "embed", "i", "iframe", "img", "input", "ins", "kbd", "label", "mark", "meter", "object", "output", "picture",
        "progress", "q", "ruby", "s", "samp", "select", "slot", "small", "span", "strong", "sub", "sup", "svg",
        "textarea", "time", "u", "var", "video", "wbr",
    };

    public static bool IsVoid(string tagName) => Void.Contains(tagName);

    public static bool IsRawText(string tagName) => RawText.Contains(tagName);

    public static bool IsBlock(Node node) => node is Element element && !Inline.Contains(element.TagName) || node is CommentNode;

    /// <summary>True when an element's children can each go on their own line without changing the page.</summary>
    public static bool CanIndentChildren(Element element)
    {
        if (!element.HasChildren || Inline.Contains(element.TagName) || WhitespaceSensitive.Contains(element.TagName))
            return false;

        foreach (var child in element.Children)
        {
            if (!IsBlock(child))
                return false;
        }

        return true;
    }
}

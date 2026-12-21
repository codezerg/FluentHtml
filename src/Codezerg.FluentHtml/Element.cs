using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Codezerg.FluentHtml;

/// <summary>An HTML element: a tag name, attributes and children.</summary>
public class Element : Node
{
    public Element(string tagName)
    {
        TagName = tagName ?? throw new ArgumentNullException(nameof(tagName));
    }

    public string TagName { get; }

    // Created on first use: most elements have no attributes, and void elements have no children.
    private Dictionary<string, string> _attributes;
    private List<Node> _children;

    /// <summary>Attributes in the order they were set. A null value is a bare boolean attribute, such as <c>required</c>.</summary>
    public Dictionary<string, string> Attributes => _attributes ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public List<Node> Children => _children ??= new List<Node>();

    internal bool HasChildren => _children != null && _children.Count > 0;

    /// <summary>
    /// Adds a child. Attributes go on this element, groups are unpacked, and null is skipped,
    /// so <c>when(...)</c> and <c>cond ? x : null</c> can sit in a children list.
    /// </summary>
    public void Add(Node child)
    {
        switch (child)
        {
            case null:
                return;
            case HtmlAttribute attribute:
                attribute.ApplyTo(this);
                return;
            case Group group:
                RuntimeHelpers.EnsureSufficientExecutionStack();
                foreach (var grandchild in group.Children)
                    Add(grandchild);
                return;
            default:
                Children.Add(child);
                return;
        }
    }

    /// <summary>Sets an attribute. A null value makes it a bare boolean attribute. <c>class</c> adds to the classes already there.</summary>
    public void SetAttribute(string name, string value)
    {
        if (string.IsNullOrEmpty(name))
            return;

        if (value != null && string.Equals(name, "class", StringComparison.OrdinalIgnoreCase)
            && _attributes != null && _attributes.TryGetValue("class", out var existing) && !string.IsNullOrEmpty(existing))
        {
            value = MergeClasses(existing, value);
        }

        Attributes[name] = value;
    }

    public void RemoveAttribute(string name) => _attributes?.Remove(name);

    public override void WriteTo(HtmlWriter writer)
    {
        // Rendering is recursive. Absurdly deep trees, say from user data nested thousands of levels,
        // throw InsufficientExecutionStackException, which can be caught, instead of crashing the process.
        RuntimeHelpers.EnsureSufficientExecutionStack();

        writer.WriteStartTag(TagName, _attributes);
        if (HtmlRules.IsVoid(TagName))
            return;

        if (_children != null)
        {
            bool lineBreaks = writer.Indented && HtmlRules.CanIndentChildren(this);
            int level = writer.Depth;
            for (int i = 0; i < _children.Count; i++)
            {
                if (lineBreaks)
                    writer.WriteLineBreak(level);
                _children[i].WriteTo(writer);
            }

            if (lineBreaks)
                writer.WriteLineBreak(level - 1);
        }

        writer.WriteEndTag(TagName);
    }


    private static string MergeClasses(string existing, string added)
    {
        var classes = new List<string>(existing.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        foreach (var name in added.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!classes.Contains(name))
                classes.Add(name);
        }

        return string.Join(" ", classes);
    }
}

using System.Collections.Generic;

namespace Codezerg.FluentHtml;

/// <summary>
/// Several nodes with no wrapper element. Inside an element its children are added one by one,
/// attributes included, so a component can return a group of attributes too.
/// </summary>
public sealed class Group : Node
{
    public Group(IEnumerable<Node> children)
    {
        if (children == null)
            return;

        foreach (var child in children)
        {
            if (child != null)
                Children.Add(child);
        }
    }

    public List<Node> Children { get; } = new List<Node>();

    public override void WriteTo(HtmlWriter writer)
    {
        bool lineBreaks = writer.Indented && Children.TrueForAll(HtmlRules.IsBlock);
        for (int i = 0; i < Children.Count; i++)
        {
            if (lineBreaks && i > 0)
                writer.WriteLineBreak(writer.Depth);
            Children[i].WriteTo(writer);
        }
    }
}

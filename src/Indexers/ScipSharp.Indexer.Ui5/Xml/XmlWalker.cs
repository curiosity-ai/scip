namespace ScipSharp.Indexer.Ui5.Xml;

/// <summary>Pre-order traversal of an element tree with a context flowing from parents to children, without recursion.</summary>
internal static class XmlWalker
{
    /// <summary>
    /// Visits <paramref name="root"/> and its descendants in document order. <paramref name="visit"/> receives the
    /// context computed for the parent and returns the context for the element's children.
    /// </summary>
    public static void Walk<T>(XmlElement root, T context, Func<XmlElement, T, T> visit)
    {
        var stack = new Stack<(XmlElement Element, T Context)>();
        stack.Push((root, context));
        while (stack.Count > 0)
        {
            var (element, ctx) = stack.Pop();
            var childContext = visit(element, ctx);
            for (var i = element.Children.Count - 1; i >= 0; i--)
            {
                if (element.Children[i] is XmlElement child)
                {
                    stack.Push((child, childContext));
                }
            }
        }
    }
}

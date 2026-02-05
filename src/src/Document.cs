using S = System;
using G = System.Collections.Generic;
namespace Heex
{
    public class Document: INode
    {
        readonly G::IReadOnlyList<INode> children__460;
        readonly Span ? span__461;
        public string NodeType()
        {
            return "document";
        }
        public string ToString()
        {
            return "Document(" + S::Convert.ToString(this.children__460.Count) + " children)";
        }
        public Document(G::IReadOnlyList<INode> children__467, Span ? span__468)
        {
            this.children__460 = children__467;
            this.span__461 = span__468;
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__460;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__461;
            }
        }
    }
}

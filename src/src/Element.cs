using G = System.Collections.Generic;
namespace Heex
{
    public class Element: INode
    {
        readonly string tag__478;
        readonly G::IReadOnlyList<IAttribute> attributes__479;
        readonly G::IReadOnlyList<INode> children__480;
        readonly bool selfClosing__481;
        readonly Span ? span__482;
        public string NodeType()
        {
            return "element";
        }
        public string ToString()
        {
            return "<" + this.tag__478 + ">";
        }
        public Element(string tag__488, G::IReadOnlyList<IAttribute> attributes__489, G::IReadOnlyList<INode> children__490, bool selfClosing__491, Span ? span__492)
        {
            this.tag__478 = tag__488;
            this.attributes__479 = attributes__489;
            this.children__480 = children__490;
            this.selfClosing__481 = selfClosing__491;
            this.span__482 = span__492;
        }
        public string Tag
        {
            get
            {
                return this.tag__478;
            }
        }
        public G::IReadOnlyList<IAttribute> Attributes
        {
            get
            {
                return this.attributes__479;
            }
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__480;
            }
        }
        public bool SelfClosing
        {
            get
            {
                return this.selfClosing__481;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__482;
            }
        }
    }
}

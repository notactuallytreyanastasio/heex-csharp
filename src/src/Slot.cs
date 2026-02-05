using G = System.Collections.Generic;
namespace Heex
{
    public class Slot: INode
    {
        readonly string name__561;
        readonly G::IReadOnlyList<IAttribute> attributes__562;
        readonly G::IReadOnlyList<INode> children__563;
        readonly string ? letBinding__564;
        readonly Span ? span__565;
        public string NodeType()
        {
            return "slot";
        }
        public string ToString()
        {
            return "<:" + this.name__561 + ">";
        }
        public Slot(string name__571, G::IReadOnlyList<IAttribute> attributes__572, G::IReadOnlyList<INode> children__573, string ? letBinding__574, Span ? span__575)
        {
            this.name__561 = name__571;
            this.attributes__562 = attributes__572;
            this.children__563 = children__573;
            this.letBinding__564 = letBinding__574;
            this.span__565 = span__575;
        }
        public string Name
        {
            get
            {
                return this.name__561;
            }
        }
        public G::IReadOnlyList<IAttribute> Attributes
        {
            get
            {
                return this.attributes__562;
            }
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__563;
            }
        }
        public string ? LetBinding
        {
            get
            {
                return this.letBinding__564;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__565;
            }
        }
    }
}

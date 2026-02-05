using G = System.Collections.Generic;
namespace Heex
{
    public class Component: INode
    {
        readonly ComponentType componentType__544;
        readonly string name__545;
        readonly G::IReadOnlyList<IAttribute> attributes__546;
        readonly G::IReadOnlyList<INode> children__547;
        readonly G::IReadOnlyList<Slot> slots__548;
        readonly Span ? span__549;
        public string NodeType()
        {
            return "component";
        }
        public string ToString()
        {
            string return__231;
            if (this.componentType__544.Kind == "local")
            {
                return__231 = "<." + this.name__545 + ">";
            }
            else
            {
                return__231 = "<" + this.name__545 + ">";
            }
            return return__231;
        }
        public Component(ComponentType componentType__555, string name__556, G::IReadOnlyList<IAttribute> attributes__557, G::IReadOnlyList<INode> children__558, G::IReadOnlyList<Slot> slots__559, Span ? span__560)
        {
            this.componentType__544 = componentType__555;
            this.name__545 = name__556;
            this.attributes__546 = attributes__557;
            this.children__547 = children__558;
            this.slots__548 = slots__559;
            this.span__549 = span__560;
        }
        public ComponentType ComponentType
        {
            get
            {
                return this.componentType__544;
            }
        }
        public string Name
        {
            get
            {
                return this.name__545;
            }
        }
        public G::IReadOnlyList<IAttribute> Attributes
        {
            get
            {
                return this.attributes__546;
            }
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__547;
            }
        }
        public G::IReadOnlyList<Slot> Slots
        {
            get
            {
                return this.slots__548;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__549;
            }
        }
    }
}

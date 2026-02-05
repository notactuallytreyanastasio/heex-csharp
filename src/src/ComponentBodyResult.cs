using G = System.Collections.Generic;
namespace Heex
{
    class ComponentBodyResult
    {
        readonly G::IReadOnlyList<INode> children__761;
        readonly G::IReadOnlyList<Slot> slots__762;
        public ComponentBodyResult(G::IReadOnlyList<INode> children__764, G::IReadOnlyList<Slot> slots__765)
        {
            this.children__761 = children__764;
            this.slots__762 = slots__765;
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__761;
            }
        }
        public G::IReadOnlyList<Slot> Slots
        {
            get
            {
                return this.slots__762;
            }
        }
    }
}

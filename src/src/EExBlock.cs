using G = System.Collections.Generic;
namespace Heex
{
    public class EExBlock: INode
    {
        readonly string blockType__594;
        readonly string expression__595;
        readonly G::IReadOnlyList<EExClause> clauses__596;
        readonly Span ? span__597;
        public string NodeType()
        {
            return "eex_block";
        }
        public string ToString()
        {
            return "<%= " + this.blockType__594 + " " + this.expression__595 + " do %>";
        }
        public EExBlock(string blockType__603, string expression__604, G::IReadOnlyList<EExClause> clauses__605, Span ? span__606)
        {
            this.blockType__594 = blockType__603;
            this.expression__595 = expression__604;
            this.clauses__596 = clauses__605;
            this.span__597 = span__606;
        }
        public string BlockType
        {
            get
            {
                return this.blockType__594;
            }
        }
        public string Expression
        {
            get
            {
                return this.expression__595;
            }
        }
        public G::IReadOnlyList<EExClause> Clauses
        {
            get
            {
                return this.clauses__596;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__597;
            }
        }
    }
}

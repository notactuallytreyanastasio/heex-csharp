using G = System.Collections.Generic;
namespace Heex
{
    public class EExClause
    {
        readonly string clauseType__607;
        readonly string ? expression__608;
        readonly G::IReadOnlyList<INode> children__609;
        readonly Span ? span__610;
        public string ToString()
        {
            return "<% " + this.clauseType__607 + " %>";
        }
        public EExClause(string clauseType__614, string ? expression__615, G::IReadOnlyList<INode> children__616, Span ? span__617)
        {
            this.clauseType__607 = clauseType__614;
            this.expression__608 = expression__615;
            this.children__609 = children__616;
            this.span__610 = span__617;
        }
        public string ClauseType
        {
            get
            {
                return this.clauseType__607;
            }
        }
        public string ? Expression
        {
            get
            {
                return this.expression__608;
            }
        }
        public G::IReadOnlyList<INode> Children
        {
            get
            {
                return this.children__609;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__610;
            }
        }
    }
}

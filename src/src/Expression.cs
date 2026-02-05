namespace Heex
{
    public class Expression: INode
    {
        readonly string code__529;
        readonly Span ? span__530;
        public string NodeType()
        {
            return "expression";
        }
        public string ToString()
        {
            return "Expression(" + this.code__529 + ")";
        }
        public Expression(string code__536, Span ? span__537)
        {
            this.code__529 = code__536;
            this.span__530 = span__537;
        }
        public string Code
        {
            get
            {
                return this.code__529;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__530;
            }
        }
    }
}

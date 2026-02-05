namespace Heex
{
    public class SpreadAttribute: IAttribute
    {
        readonly Expression expression__513;
        readonly Span ? span__514;
        public string AttributeType()
        {
            return "spread";
        }
        public SpreadAttribute(Expression expression__518, Span ? span__519)
        {
            this.expression__513 = expression__518;
            this.span__514 = span__519;
        }
        public Expression Expression
        {
            get
            {
                return this.expression__513;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__514;
            }
        }
    }
}

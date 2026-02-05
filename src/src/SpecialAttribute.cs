namespace Heex
{
    public class SpecialAttribute: IAttribute
    {
        readonly string kind__520;
        readonly Expression expression__521;
        readonly Span ? span__522;
        public string AttributeType()
        {
            return "special";
        }
        public SpecialAttribute(string kind__526, Expression expression__527, Span ? span__528)
        {
            this.kind__520 = kind__526;
            this.expression__521 = expression__527;
            this.span__522 = span__528;
        }
        public string Kind
        {
            get
            {
                return this.kind__520;
            }
        }
        public Expression Expression
        {
            get
            {
                return this.expression__521;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__522;
            }
        }
    }
}

namespace Heex
{
    public class DynamicAttribute: IAttribute
    {
        readonly string name__504;
        readonly Expression expression__505;
        readonly Span ? span__506;
        public string AttributeType()
        {
            return "dynamic";
        }
        public DynamicAttribute(string name__510, Expression expression__511, Span ? span__512)
        {
            this.name__504 = name__510;
            this.expression__505 = expression__511;
            this.span__506 = span__512;
        }
        public string Name
        {
            get
            {
                return this.name__504;
            }
        }
        public Expression Expression
        {
            get
            {
                return this.expression__505;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__506;
            }
        }
    }
}

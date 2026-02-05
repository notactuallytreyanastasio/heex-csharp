namespace Heex
{
    public class StaticAttribute: IAttribute
    {
        readonly string name__495;
        readonly string value__496;
        readonly Span ? span__497;
        public string AttributeType()
        {
            return "static";
        }
        public StaticAttribute(string name__501, string value__502, Span ? span__503)
        {
            this.name__495 = name__501;
            this.value__496 = value__502;
            this.span__497 = span__503;
        }
        public string Name
        {
            get
            {
                return this.name__495;
            }
        }
        public string Value
        {
            get
            {
                return this.value__496;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__497;
            }
        }
    }
}

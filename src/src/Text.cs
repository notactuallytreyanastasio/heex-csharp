namespace Heex
{
    public class Text: INode
    {
        readonly string content__469;
        readonly Span ? span__470;
        public string NodeType()
        {
            return "text";
        }
        public string ToString()
        {
            return "Text(" + "\u0022" + this.content__469 + "\u0022" + ")";
        }
        public Text(string content__476, Span ? span__477)
        {
            this.content__469 = content__476;
            this.span__470 = span__477;
        }
        public string Content
        {
            get
            {
                return this.content__469;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__470;
            }
        }
    }
}

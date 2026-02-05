namespace Heex
{
    public class Comment: INode
    {
        readonly string content__618;
        readonly Span ? span__619;
        public string NodeType()
        {
            return "comment";
        }
        public string ToString()
        {
            return "<!-- " + this.content__618 + " -->";
        }
        public Comment(string content__625, Span ? span__626)
        {
            this.content__618 = content__625;
            this.span__619 = span__626;
        }
        public string Content
        {
            get
            {
                return this.content__618;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__619;
            }
        }
    }
}

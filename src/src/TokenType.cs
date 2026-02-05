namespace Heex
{
    public class TokenType
    {
        public static readonly TokenType Text = new TokenType("text");
        public static readonly TokenType Whitespace = new TokenType("whitespace");
        public static readonly TokenType TagOpen = new TokenType("tag_open");
        public static readonly TokenType TagClose = new TokenType("tag_close");
        public static readonly TokenType TagSelfClose = new TokenType("tag_self_close");
        public static readonly TokenType TagEnd = new TokenType("tag_end");
        public static readonly TokenType ComponentOpen = new TokenType("component_open");
        public static readonly TokenType ComponentClose = new TokenType("component_close");
        public static readonly TokenType SlotOpen = new TokenType("slot_open");
        public static readonly TokenType SlotClose = new TokenType("slot_close");
        public static readonly TokenType AttrName = new TokenType("attr_name");
        public static readonly TokenType AttrEquals = new TokenType("attr_equals");
        public static readonly TokenType AttrValue = new TokenType("attr_value");
        public static readonly TokenType ExprOpen = new TokenType("expr_open");
        public static readonly TokenType ExprClose = new TokenType("expr_close");
        public static readonly TokenType ExprContent = new TokenType("expr_content");
        public static readonly TokenType EExOpen = new TokenType("eex_open");
        public static readonly TokenType EExOutput = new TokenType("eex_output");
        public static readonly TokenType EExComment = new TokenType("eex_comment");
        public static readonly TokenType EExClose = new TokenType("eex_close");
        public static readonly TokenType EExContent = new TokenType("eex_content");
        public static readonly TokenType CommentOpen = new TokenType("comment_open");
        public static readonly TokenType CommentClose = new TokenType("comment_close");
        public static readonly TokenType CommentContent = new TokenType("comment_content");
        public static readonly TokenType Eof = new TokenType("eof");
        string kind__971;
        public TokenType(string k__973)
        {
            this.kind__971 = k__973;
        }
        public string ToString()
        {
            return this.kind__971;
        }
        public string Kind
        {
            get
            {
                return this.kind__971;
            }
            set
            {
                this.kind__971 = value;
            }
        }
    }
}

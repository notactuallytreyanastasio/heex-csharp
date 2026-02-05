namespace Heex
{
    public class Token
    {
        readonly TokenType tokenType__977;
        readonly string value__978;
        readonly Span span__979;
        public string ToString()
        {
            return this.tokenType__977.Kind + "(" + "\u0022" + this.value__978 + "\u0022" + ")";
        }
        public Token(TokenType tokenType__983, string value__984, Span span__985)
        {
            this.tokenType__977 = tokenType__983;
            this.value__978 = value__984;
            this.span__979 = span__985;
        }
        public TokenType TokenType
        {
            get
            {
                return this.tokenType__977;
            }
        }
        public string Value
        {
            get
            {
                return this.value__978;
            }
        }
        public Span Span
        {
            get
            {
                return this.span__979;
            }
        }
    }
}

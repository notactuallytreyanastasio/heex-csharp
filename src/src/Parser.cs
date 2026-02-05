using G = System.Collections.Generic;
using C = TemperLang.Core;
namespace Heex
{
    public class Parser
    {
        readonly G::IReadOnlyList<Token> tokens__696;
        int pos__697;
        G::IList<string> errors__698;
        public Parser(G::IReadOnlyList<Token> tokenList__700)
        {
            this.tokens__696 = tokenList__700;
            this.pos__697 = 0;
        }
        public bool IsDone()
        {
            bool return__284;
            TokenType t___5598;
            if (this.pos__697 >= this.tokens__696.Count)
            {
                return__284 = true;
            }
            else
            {
                t___5598 = this.Current().TokenType;
                return__284 = t___5598 == TokenType.Eof;
            }
            return return__284;
        }
        public Token Current()
        {
            Token return__285;
            int t___5592;
            if (this.pos__697 >= this.tokens__696.Count)
            {
                t___5592 = this.tokens__696.Count;
                return__285 = this.tokens__696[t___5592 - 1];
            }
            else
            {
                return__285 = this.tokens__696[this.pos__697];
            }
            return return__285;
        }
        public TokenType Peek()
        {
            return this.Current().TokenType;
        }
        public TokenType PeekNext()
        {
            TokenType return__287;
            Token t___5586;
            if (this.pos__697 + 1 >= this.tokens__696.Count)
            {
                return__287 = TokenType.Eof;
            }
            else
            {
                t___5586 = this.tokens__696[this.pos__697 + 1];
                return__287 = t___5586.TokenType;
            }
            return return__287;
        }
        public bool Check(TokenType t__711)
        {
            return this.Peek().Kind == t__711.Kind;
        }
        public Token Advance()
        {
            Token tok__715 = this.Current();
            int t___3340 = this.pos__697 + 1;
            this.pos__697 = t___3340;
            return tok__715;
        }
        public Token ? Expect(TokenType t__717)
        {
            Token ? return__290;
            string t___5576;
            string t___5578;
            if (this.Check(t__717))
            {
                return__290 = this.Advance();
            }
            else
            {
                t___5576 = t__717.Kind;
                t___5578 = this.Peek().Kind;
                this.Error("Expected " + t___5576 + ", got " + t___5578);
                return__290 = null;
            }
            return return__290;
        }
        public void Error(string msg__720)
        {
            Token tok__722 = this.Current();
            string t___5572 = tok__722.Span.Start.ToString();
            C::Listed.Add(this.errors__698, t___5572 + ": " + msg__720);
        }
        public G::IReadOnlyList<Token> Tokens
        {
            get
            {
                return this.tokens__696;
            }
        }
        public int Pos
        {
            get
            {
                return this.pos__697;
            }
            set
            {
                this.pos__697 = value;
            }
        }
        public G::IList<string> Errors
        {
            get
            {
                return this.errors__698;
            }
            set
            {
                this.errors__698 = value;
            }
        }
    }
}

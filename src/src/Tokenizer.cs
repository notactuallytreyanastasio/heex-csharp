using S = System;
using G = System.Collections.Generic;
using C = TemperLang.Core;
namespace Heex
{
    public class Tokenizer
    {
        readonly string chars__1027;
        int pos__1028;
        int line__1029;
        int column__1030;
        G::IList<string> errors__1031;
        G::IList<Token> tokens__1032;
        public Tokenizer(string input__1034)
        {
            this.chars__1027 = input__1034;
            this.pos__1028 = 0;
            this.line__1029 = 1;
            this.column__1030 = 1;
        }
        public bool IsDone()
        {
            return !C::StringUtil.HasIndex(this.chars__1027, this.pos__1028);
        }
        public int ? Peek()
        {
            int ? return__353;
            if (this.IsDone())
            {
                return__353 = null;
            }
            else
            {
                return__353 = C::StringUtil.Get(this.chars__1027, this.pos__1028);
            }
            return return__353;
        }
        public int ? PeekAhead(int n__1041)
        {
            int ? return__354;
            int t___5850;
            {
                {
                    int idx__1043 = this.pos__1028;
                    int i__1044 = 0;
                    while (i__1044 < n__1041)
                    {
                        if (!C::StringUtil.HasIndex(this.chars__1027, idx__1043))
                        {
                            return__354 = null;
                            goto fn__1042;
                        }
                        t___5850 = C::StringUtil.Next(this.chars__1027, idx__1043);
                        idx__1043 = t___5850;
                        i__1044 = i__1044 + 1;
                    }
                    if (C::StringUtil.HasIndex(this.chars__1027, idx__1043))
                    {
                        return__354 = C::StringUtil.Get(this.chars__1027, idx__1043);
                    }
                    else
                    {
                        return__354 = null;
                    }
                }
                fn__1042:
                {
                }
            }
            return return__354;
        }
        public bool Matches(string s__1046)
        {
            bool return__355;
            int t___5847;
            int t___5848;
            {
                {
                    int pi__1048 = this.pos__1028;
                    int si__1049 = 0;
                    while (true)
                    {
                        if (!C::StringUtil.HasIndex(s__1046, si__1049)) break;
                        if (!C::StringUtil.HasIndex(this.chars__1027, pi__1048))
                        {
                            return__355 = false;
                            goto fn__1047;
                        }
                        if (C::StringUtil.Get(this.chars__1027, pi__1048) != C::StringUtil.Get(s__1046, si__1049))
                        {
                            return__355 = false;
                            goto fn__1047;
                        }
                        t___5847 = C::StringUtil.Next(this.chars__1027, pi__1048);
                        pi__1048 = t___5847;
                        t___5848 = C::StringUtil.Next(s__1046, si__1049);
                        si__1049 = t___5848;
                    }
                    return__355 = true;
                }
                fn__1047:
                {
                }
            }
            return return__355;
        }
        public int Advance()
        {
            int c__1052 = C::StringUtil.Get(this.chars__1027, this.pos__1028);
            int t___5842 = C::StringUtil.Next(this.chars__1027, this.pos__1028);
            this.pos__1028 = t___5842;
            if (c__1052 == Chars.Newline)
            {
                int t___1168 = this.line__1029 + 1;
                this.line__1029 = t___1168;
                this.column__1030 = 1;
            }
            else
            {
                int t___1167 = this.column__1030 + 1;
                this.column__1030 = t___1167;
            }
            return c__1052;
        }
        public string AdvanceBy(int n__1054)
        {
            int t___5839;
            int start__1056 = this.pos__1028;
            int i__1057 = 0;
            while (i__1057 < n__1054)
            {
                if (C::StringUtil.HasIndex(this.chars__1027, this.pos__1028))
                {
                    int c__1058 = C::StringUtil.Get(this.chars__1027, this.pos__1028);
                    t___5839 = C::StringUtil.Next(this.chars__1027, this.pos__1028);
                    this.pos__1028 = t___5839;
                    if (c__1058 == Chars.Newline)
                    {
                        int t___1165 = this.line__1029 + 1;
                        this.line__1029 = t___1165;
                        this.column__1030 = 1;
                    }
                    else
                    {
                        int t___1164 = this.column__1030 + 1;
                        this.column__1030 = t___1164;
                    }
                }
                i__1057 = i__1057 + 1;
            }
            return C::StringUtil.Slice(this.chars__1027, start__1056, this.pos__1028);
        }
        public string SliceFrom(int start__1060)
        {
            return C::StringUtil.Slice(this.chars__1027, start__1060, this.pos__1028);
        }
        public Location Location()
        {
            return new Location(this.line__1029, this.column__1030, 0);
        }
        public void Error(string msg__1065)
        {
            string t___5832 = S::Convert.ToString(this.line__1029);
            string t___5833 = S::Convert.ToString(this.column__1030);
            C::Listed.Add(this.errors__1031, t___5832 + ":" + t___5833 + ": " + msg__1065);
        }
        public void AddToken(TokenType tokenType__1068, string value__1069, Location start__1070)
        {
            Location t___5828 = this.Location();
            Span span__1072 = new Span(start__1070, t___5828);
            Token t___5830 = new Token(tokenType__1068, value__1069, span__1072);
            C::Listed.Add(this.tokens__1032, t___5830);
        }
        public string Chars
        {
            get
            {
                return this.chars__1027;
            }
        }
        public int Pos
        {
            get
            {
                return this.pos__1028;
            }
            set
            {
                this.pos__1028 = value;
            }
        }
        public int Line
        {
            get
            {
                return this.line__1029;
            }
            set
            {
                this.line__1029 = value;
            }
        }
        public int Column
        {
            get
            {
                return this.column__1030;
            }
            set
            {
                this.column__1030 = value;
            }
        }
        public G::IList<string> Errors
        {
            get
            {
                return this.errors__1031;
            }
            set
            {
                this.errors__1031 = value;
            }
        }
        public G::IList<Token> Tokens
        {
            get
            {
                return this.tokens__1032;
            }
            set
            {
                this.tokens__1032 = value;
            }
        }
    }
}

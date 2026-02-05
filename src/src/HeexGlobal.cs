using S = System;
using G = System.Collections.Generic;
using T = System.Text;
using C = TemperLang.Core;
namespace Heex
{
    public static class HeexGlobal
    {
        internal static G::IReadOnlyList<INode> parseChildren__389(Parser p__730, string ? closingTag__731)
        {
            bool t___5309;
            bool t___3038;
            INode ? t___3042;
            G::IList<INode> children__733 = new G::List<INode>();
            while (true)
            {
                if (p__730.IsDone()) break;
                if (!(closingTag__731 == null))
                {
                    string closingTag___1527 = closingTag__731!;
                    t___5309 = isClosingTag__390(p__730, closingTag___1527);
                    t___3038 = t___5309;
                }
                else
                {
                    t___3038 = false;
                }
                if (t___3038) break;
                if (p__730.Check(TokenType.SlotClose)) break;
                if (p__730.Check(TokenType.ComponentClose)) break;
                if (p__730.Check(TokenType.TagClose)) break;
                t___3042 = parseNode__391(p__730);
                INode ? node__734 = t___3042;
                if (!(node__734 == null)) C::Listed.Add(children__733, node__734!);
            }
            return C::Listed.ToReadOnlyList(children__733);
        }
        internal static INode ? parseNode__391(Parser p__738)
        {
            INode ? return__296;
            TokenType t__740 = p__738.Peek();
            string kind__741 = t__740.Kind;
            if (kind__741 == "text")
            {
                return__296 = parseText__392(p__738);
            }
            else if (kind__741 == "tag_open")
            {
                return__296 = parseElement__393(p__738);
            }
            else if (kind__741 == "component_open")
            {
                return__296 = parseComponent__394(p__738);
            }
            else if (kind__741 == "slot_open")
            {
                return__296 = parseSlot__396(p__738);
            }
            else if (kind__741 == "expr_open")
            {
                return__296 = parseExpression__399(p__738);
            }
            else if (kind__741 == "eex_open")
            {
                return__296 = parseEEx__400(p__738, EExType.Exec);
            }
            else if (kind__741 == "eex_output")
            {
                return__296 = parseEEx__400(p__738, EExType.Output);
            }
            else if (kind__741 == "eex_comment")
            {
                return__296 = parseEEx__400(p__738, EExType.Comment);
            }
            else if (kind__741 == "comment_open")
            {
                return__296 = parseComment__405(p__738);
            }
            else
            {
                p__738.Error("Unexpected token: " + kind__741);
                p__738.Advance();
                return__296 = null;
            }
            return return__296;
        }
        internal static void renderNode__406(INode node__847, T::StringBuilder out__848)
        {
            string t___5116;
            string t___5117;
            Element t___2887;
            Component t___2888;
            Slot t___2889;
            Expression t___2890;
            EEx t___2891;
            EExBlock t___2892;
            Comment t___2893;
            if (node__847 is Text)
            {
                t___5116 = ((Text) node__847).Content;
                t___5117 = escapeHtml__415(t___5116);
                out__848.Append(t___5117);
            }
            else if (node__847 is Element)
            {
                t___2887 = (Element) node__847;
                renderElement__407(t___2887, out__848);
            }
            else if (node__847 is Component)
            {
                t___2888 = (Component) node__847;
                renderComponent__408(t___2888, out__848);
            }
            else if (node__847 is Slot)
            {
                t___2889 = (Slot) node__847;
                renderSlot__409(t___2889, out__848);
            }
            else if (node__847 is Expression)
            {
                t___2890 = (Expression) node__847;
                renderExpression__411(t___2890, out__848);
            }
            else if (node__847 is EEx)
            {
                t___2891 = (EEx) node__847;
                renderEEx__412(t___2891, out__848);
            }
            else if (node__847 is EExBlock)
            {
                t___2892 = (EExBlock) node__847;
                renderEExBlock__413(t___2892, out__848);
            }
            else if (node__847 is Comment)
            {
                t___2893 = (Comment) node__847;
                renderComment__414(t___2893, out__848);
            }
        }
        public static G::IReadOnlyList<string> VoidElements;
        internal static bool listContainsIgnoreCase__380(G::IReadOnlyList<string> list__627, string item__628)
        {
            bool return__263;
            {
                {
                    G::IReadOnlyList<string> this__3787 = list__627;
                    int n__3788 = this__3787.Count;
                    int i__3789 = 0;
                    while (i__3789 < n__3788)
                    {
                        string el__3790 = this__3787[i__3789];
                        i__3789 = i__3789 + 1;
                        string elem__630 = el__3790;
                        if (elem__630 == item__628)
                        {
                            return__263 = true;
                            goto fn__629;
                        }
                    }
                    return__263 = false;
                }
                fn__629:
                {
                }
            }
            return return__263;
        }
        public static bool IsVoidElement(string tag__631)
        {
            return listContainsIgnoreCase__380(VoidElements, tag__631);
        }
        internal static bool startsWithChar__381(string s__633, int c__634)
        {
            bool return__265;
            int t___5862;
            if (C::StringUtil.HasIndex(s__633, 0))
            {
                t___5862 = C::StringUtil.Get(s__633, 0);
                return__265 = t___5862 == c__634;
            }
            else
            {
                return__265 = false;
            }
            return return__265;
        }
        public static bool IsLocalComponent(string name__636)
        {
            return startsWithChar__381(name__636, 46);
        }
        public static bool IsRemoteComponent(string name__638)
        {
            bool return__267;
            {
                {
                    if (!C::StringUtil.HasIndex(name__638, 0))
                    {
                        return__267 = false;
                        goto fn__639;
                    }
                    int first__640 = C::StringUtil.Get(name__638, 0);
                    if (first__640 >= 65)
                    {
                        return__267 = first__640 <= 90;
                    }
                    else
                    {
                        return__267 = false;
                    }
                }
                fn__639:
                {
                }
            }
            return return__267;
        }
        public static bool IsSlot(string name__641)
        {
            return startsWithChar__381(name__641, 58);
        }
        public static bool IsWhitespace(int c__1013)
        {
            bool return__344;
            if (c__1013 == Chars.Space)
            {
                return__344 = true;
            }
            else if (c__1013 == Chars.Tab)
            {
                return__344 = true;
            }
            else if (c__1013 == Chars.Newline)
            {
                return__344 = true;
            }
            else
            {
                return__344 = c__1013 == Chars.Cr;
            }
            return return__344;
        }
        internal static string trimString__436(string s__1144)
        {
            string return__376;
            int t___5820;
            int t___5821;
            int startIdx__1146 = 0;
            int t___5817 = s__1144.Length;
            int endIdx__1147 = t___5817;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__1144, startIdx__1146)) break;
                int c__1148 = C::StringUtil.Get(s__1144, startIdx__1146);
                if (!IsWhitespace(c__1148)) break;
                t___5820 = C::StringUtil.Next(s__1144, startIdx__1146);
                startIdx__1146 = t___5820;
            }
            while (true)
            {
                t___5821 = C::StringUtil.Prev(s__1144, endIdx__1147);
                if (!C::StringUtil.HasIndex(s__1144, t___5821)) break;
                int prevIdx__1149 = C::StringUtil.Prev(s__1144, endIdx__1147);
                if (!C::StringUtil.HasIndex(s__1144, prevIdx__1149)) break;
                int c__1150 = C::StringUtil.Get(s__1144, prevIdx__1149);
                if (!IsWhitespace(c__1150)) break;
                endIdx__1147 = prevIdx__1149;
            }
            if (!C::StringUtil.HasIndex(s__1144, startIdx__1146))
            {
                return__376 = "";
            }
            else
            {
                return__376 = C::StringUtil.Slice(s__1144, startIdx__1146, endIdx__1147);
            }
            return return__376;
        }
        internal static void tokenizeEEx__435(Tokenizer t__1138)
        {
            bool t___5807;
            Location t___5814;
            bool t___3554;
            Location start__1140 = t__1138.Location();
            t__1138.AdvanceBy(2);
            TokenType eexType__1141 = TokenType.EExOpen;
            if (t__1138.Peek() == Chars.Equals)
            {
                t__1138.Advance();
                eexType__1141 = TokenType.EExOutput;
            }
            else if (t__1138.Peek() == Chars.Hash)
            {
                t__1138.Advance();
                eexType__1141 = TokenType.EExComment;
            }
            t__1138.AddToken(eexType__1141, "", start__1140);
            int startPos__1142 = t__1138.Pos;
            while (true)
            {
                if (!t__1138.IsDone())
                {
                    t___5807 = t__1138.Matches("%>");
                    t___3554 = !t___5807;
                }
                else
                {
                    t___3554 = false;
                }
                if (!t___3554) break;
                t__1138.Advance();
            }
            string content__1143 = t__1138.SliceFrom(startPos__1142);
            string t___5810 = trimString__436(content__1143);
            t__1138.AddToken(TokenType.EExContent, t___5810, start__1140);
            if (t__1138.Matches("%>"))
            {
                t__1138.AdvanceBy(2);
                t___5814 = t__1138.Location();
                t__1138.AddToken(TokenType.EExClose, "%>", t___5814);
            }
            else t__1138.Error("Unterminated EEx expression");
        }
        internal static void tokenizeComment__437(Tokenizer t__1151)
        {
            bool t___5789;
            Location t___5795;
            bool t___3539;
            Location start__1153 = t__1151.Location();
            t__1151.AdvanceBy(4);
            t__1151.AddToken(TokenType.CommentOpen, "<!--", start__1153);
            int startPos__1154 = t__1151.Pos;
            while (true)
            {
                if (!t__1151.IsDone())
                {
                    t___5789 = t__1151.Matches("-->");
                    t___3539 = !t___5789;
                }
                else
                {
                    t___3539 = false;
                }
                if (!t___3539) break;
                t__1151.Advance();
            }
            string content__1155 = t__1151.SliceFrom(startPos__1154);
            t__1151.AddToken(TokenType.CommentContent, content__1155, start__1153);
            if (t__1151.Matches("-->"))
            {
                t__1151.AdvanceBy(3);
                t___5795 = t__1151.Location();
                t__1151.AddToken(TokenType.CommentClose, "-->", t___5795);
            }
            else t__1151.Error("Unterminated comment");
        }
        public static bool IsAlpha(int c__1015)
        {
            bool return__345;
            bool t___3530;
            if (c__1015 >= Chars.LowerA)
            {
                t___3530 = c__1015 <= Chars.LowerZ;
            }
            else
            {
                t___3530 = false;
            }
            if (t___3530)
            {
                return__345 = true;
            }
            else if (c__1015 >= Chars.UpperA)
            {
                return__345 = c__1015 <= Chars.UpperZ;
            }
            else
            {
                return__345 = false;
            }
            return return__345;
        }
        public static bool IsNameStart(int c__1025)
        {
            bool return__350;
            if (IsAlpha(c__1025))
            {
                return__350 = true;
            }
            else
            {
                return__350 = c__1025 == Chars.Underscore;
            }
            return return__350;
        }
        public static bool IsDigit(int c__1019)
        {
            bool return__347;
            if (c__1019 >= Chars.Digit0)
            {
                return__347 = c__1019 <= Chars.Digit9;
            }
            else
            {
                return__347 = false;
            }
            return return__347;
        }
        public static bool IsAlphaNumeric(int c__1021)
        {
            bool return__348;
            if (IsAlpha(c__1021))
            {
                return__348 = true;
            }
            else
            {
                return__348 = IsDigit(c__1021);
            }
            return return__348;
        }
        public static bool IsNameChar(int c__1023)
        {
            bool return__349;
            if (IsAlphaNumeric(c__1023))
            {
                return__349 = true;
            }
            else if (c__1023 == Chars.Underscore)
            {
                return__349 = true;
            }
            else if (c__1023 == Chars.Dash)
            {
                return__349 = true;
            }
            else
            {
                return__349 = c__1023 == Chars.Dot;
            }
            return return__349;
        }
        internal static string readName__438(Tokenizer t__1156)
        {
            bool t___5777;
            bool t___5781;
            int t___3521;
            int t___3522;
            int startPos__1158 = t__1156.Pos;
            int ? firstChar__1159 = t__1156.Peek();
            if (!(firstChar__1159 == null))
            {
                t___5777 = true;
            }
            else
            {
                t___5777 = false;
            }
            if (t___5777)
            {
                if (firstChar__1159 == null) throw new S::Exception();
                else
                {
                    t___3522 = firstChar__1159.Value;
                }
                if (IsNameStart(t___3522))
                {
                    t__1156.Advance();
                    while (true)
                    {
                        if (t__1156.IsDone()) break;
                        int ? nextChar__1160 = t__1156.Peek();
                        if (!(nextChar__1160 == null))
                        {
                            t___5781 = true;
                        }
                        else
                        {
                            t___5781 = false;
                        }
                        if (t___5781)
                        {
                            if (nextChar__1160 == null) throw new S::Exception();
                            else
                            {
                                t___3521 = nextChar__1160.Value;
                            }
                            if (IsNameChar(t___3521)) t__1156.Advance();
                            else break;
                        }
                        else break;
                    }
                }
            }
            return t__1156.SliceFrom(startPos__1158);
        }
        internal static void skipWhitespace__439(Tokenizer t__1161)
        {
            bool t___3514;
            while (true)
            {
                if (t__1161.IsDone()) break;
                int ? c__1163 = t__1161.Peek();
                if (!(c__1163 == null))
                {
                    int c___1522 = c__1163.Value;
                    t___3514 = IsWhitespace(c___1522);
                }
                else
                {
                    t___3514 = false;
                }
                if (t___3514) t__1161.Advance();
                else break;
            }
        }
        internal static void tokenizeClosingTag__427(Tokenizer t__1092, Location start__1093)
        {
            {
                {
                    int ? c__1095 = t__1092.Peek();
                    if (c__1095 == Chars.Colon)
                    {
                        t__1092.Advance();
                        string name__1096 = readName__438(t__1092);
                        skipWhitespace__439(t__1092);
                        if (t__1092.Peek() == Chars.Gt) t__1092.Advance();
                        t__1092.AddToken(TokenType.SlotClose, name__1096, start__1093);
                        goto fn__1094;
                    }
                    if (c__1095 == Chars.Dot)
                    {
                        t__1092.Advance();
                        string name__1097 = readName__438(t__1092);
                        skipWhitespace__439(t__1092);
                        if (t__1092.Peek() == Chars.Gt) t__1092.Advance();
                        t__1092.AddToken(TokenType.ComponentClose, "." + name__1097, start__1093);
                        goto fn__1094;
                    }
                    string name__1098 = readName__438(t__1092);
                    skipWhitespace__439(t__1092);
                    if (t__1092.Peek() == Chars.Gt) t__1092.Advance();
                    if (IsRemoteComponent(name__1098)) t__1092.AddToken(TokenType.ComponentClose, name__1098, start__1093);
                    else t__1092.AddToken(TokenType.TagClose, name__1098, start__1093);
                }
                fn__1094:
                {
                }
            }
        }
        internal static void tokenizeExpression__434(Tokenizer t__1130)
        {
            int ? t___5735;
            Location t___5749;
            bool t___3482;
            bool t___3484;
            bool t___3487;
            Location start__1132 = t__1130.Location();
            t__1130.Advance();
            t__1130.AddToken(TokenType.ExprOpen, "{", start__1132);
            int startPos__1133 = t__1130.Pos;
            int depth__1134 = 1;
            while (true)
            {
                if (!t__1130.IsDone())
                {
                    t___3482 = depth__1134 > 0;
                }
                else
                {
                    t___3482 = false;
                }
                if (!t___3482) break;
                int ? c__1135 = t__1130.Peek();
                if (c__1135 == Chars.Lbrace)
                {
                    depth__1134 = depth__1134 + 1;
                    t__1130.Advance();
                }
                else if (c__1135 == Chars.Rbrace)
                {
                    depth__1134 = depth__1134 - 1;
                    if (depth__1134 > 0) t__1130.Advance();
                }
                else
                {
                    if (c__1135 == Chars.Dquote)
                    {
                        t___3484 = true;
                    }
                    else
                    {
                        t___3484 = c__1135 == Chars.Squote;
                    }
                    if (t___3484)
                    {
                        int ? quote__1136 = c__1135;
                        t__1130.Advance();
                        while (true)
                        {
                            if (!t__1130.IsDone())
                            {
                                t___5735 = t__1130.Peek();
                                t___3487 = t___5735 != quote__1136;
                            }
                            else
                            {
                                t___3487 = false;
                            }
                            if (!t___3487) break;
                            if (t__1130.Peek() == Chars.Backslash) t__1130.Advance();
                            if (!t__1130.IsDone()) t__1130.Advance();
                        }
                        if (!t__1130.IsDone()) t__1130.Advance();
                    }
                    else t__1130.Advance();
                }
            }
            string content__1137 = C::StringUtil.Slice(t__1130.Chars, startPos__1133, t__1130.Pos);
            t__1130.AddToken(TokenType.ExprContent, content__1137, start__1132);
            if (t__1130.Peek() == Chars.Rbrace)
            {
                t__1130.Advance();
                t___5749 = t__1130.Location();
                t__1130.AddToken(TokenType.ExprClose, "}", t___5749);
            }
            else t__1130.Error("Unterminated expression");
        }
        internal static void tokenizeSpreadAttribute__432(Tokenizer t__1124)
        {
            tokenizeExpression__434(t__1124);
        }
        internal static void tokenizeAttributeValue__431(Tokenizer t__1114)
        {
            int ? t___5710;
            bool t___3459;
            bool t___3464;
            bool t___3471;
            bool t___3472;
            bool t___3473;
            {
                {
                    Location start__1116 = t__1114.Location();
                    int ? c__1117 = t__1114.Peek();
                    if (c__1117 == Chars.Lbrace)
                    {
                        tokenizeExpression__434(t__1114);
                        goto fn__1115;
                    }
                    if (c__1117 == Chars.Dquote)
                    {
                        t___3459 = true;
                    }
                    else
                    {
                        t___3459 = c__1117 == Chars.Squote;
                    }
                    if (t___3459)
                    {
                        int quote__1118 = t__1114.Advance();
                        int startPos__1119 = t__1114.Pos;
                        while (true)
                        {
                            if (!t__1114.IsDone())
                            {
                                t___5710 = t__1114.Peek();
                                t___3464 = t___5710 != quote__1118;
                            }
                            else
                            {
                                t___3464 = false;
                            }
                            if (!t___3464) break;
                            t__1114.Advance();
                        }
                        string value__1120 = t__1114.SliceFrom(startPos__1119);
                        if (t__1114.Peek() == quote__1118) t__1114.Advance();
                        else t__1114.Error("Unterminated string");
                        t__1114.AddToken(TokenType.AttrValue, value__1120, start__1116);
                        goto fn__1115;
                    }
                    int startPos__1121 = t__1114.Pos;
                    while (true)
                    {
                        if (t__1114.IsDone()) break;
                        int ? ch__1122 = t__1114.Peek();
                        if (ch__1122 == null)
                        {
                            t___3473 = true;
                        }
                        else
                        {
                            int ch___1523 = ch__1122.Value;
                            if (IsWhitespace(ch___1523))
                            {
                                t___3472 = true;
                            }
                            else
                            {
                                if (ch___1523 == Chars.Gt)
                                {
                                    t___3471 = true;
                                }
                                else
                                {
                                    t___3471 = ch___1523 == Chars.Slash;
                                }
                                t___3472 = t___3471;
                            }
                            t___3473 = t___3472;
                        }
                        if (t___3473) break;
                        t__1114.Advance();
                    }
                    string value__1123 = t__1114.SliceFrom(startPos__1121);
                    if (!string.IsNullOrEmpty(value__1123)) t__1114.AddToken(TokenType.AttrValue, value__1123, start__1116);
                }
                fn__1115:
                {
                }
            }
        }
        internal static void tokenizeSpecialAttribute__433(Tokenizer t__1126)
        {
            Location t___5700;
            Location start__1128 = t__1126.Location();
            t__1126.Advance();
            string name__1129 = readName__438(t__1126);
            t__1126.AddToken(TokenType.AttrName, ":" + name__1129, start__1128);
            skipWhitespace__439(t__1126);
            if (t__1126.Peek() == Chars.Equals)
            {
                t__1126.Advance();
                t___5700 = t__1126.Location();
                t__1126.AddToken(TokenType.AttrEquals, "=", t___5700);
                skipWhitespace__439(t__1126);
                tokenizeAttributeValue__431(t__1126);
            }
        }
        internal static void tokenizeAttributes__430(Tokenizer t__1109)
        {
            Location t___5689;
            bool t___3432;
            bool t___3433;
            while (true)
            {
                if (t__1109.IsDone()) break;
                skipWhitespace__439(t__1109);
                int ? c__1111 = t__1109.Peek();
                if (c__1111 == Chars.Gt)
                {
                    t___3433 = true;
                }
                else
                {
                    if (c__1111 == Chars.Slash)
                    {
                        t___3432 = true;
                    }
                    else
                    {
                        t___3432 = c__1111 == null;
                    }
                    t___3433 = t___3432;
                }
                if (t___3433) break;
                if (c__1111 == Chars.Lbrace)
                {
                    tokenizeSpreadAttribute__432(t__1109);
                    continue;
                }
                if (c__1111 == Chars.Colon)
                {
                    tokenizeSpecialAttribute__433(t__1109);
                    continue;
                }
                Location start__1112 = t__1109.Location();
                string name__1113 = readName__438(t__1109);
                if (string.IsNullOrEmpty(name__1113))
                {
                    t__1109.Error("Expected attribute name");
                    t__1109.Advance();
                    continue;
                }
                t__1109.AddToken(TokenType.AttrName, name__1113, start__1112);
                skipWhitespace__439(t__1109);
                if (t__1109.Peek() == Chars.Equals)
                {
                    t__1109.Advance();
                    t___5689 = t__1109.Location();
                    t__1109.AddToken(TokenType.AttrEquals, "=", t___5689);
                    skipWhitespace__439(t__1109);
                    tokenizeAttributeValue__431(t__1109);
                }
            }
        }
        internal static void tokenizeSlotOpen__428(Tokenizer t__1099, Location start__1100)
        {
            Location t___5669;
            Location t___5673;
            string name__1102 = readName__438(t__1099);
            t__1099.AddToken(TokenType.SlotOpen, name__1102, start__1100);
            tokenizeAttributes__430(t__1099);
            skipWhitespace__439(t__1099);
            if (t__1099.Matches("/>"))
            {
                t__1099.AdvanceBy(2);
                t___5669 = t__1099.Location();
                t__1099.AddToken(TokenType.TagSelfClose, "/>", t___5669);
            }
            else if (t__1099.Peek() == Chars.Gt)
            {
                t__1099.Advance();
                t___5673 = t__1099.Location();
                t__1099.AddToken(TokenType.TagEnd, ">", t___5673);
            }
        }
        internal static void tokenizeComponentOpen__429(Tokenizer t__1103, Location start__1104, bool isLocal__1105)
        {
            Location t___5657;
            Location t___5661;
            string name__1107 = readName__438(t__1103);
            string fullName__1108;
            if (isLocal__1105)
            {
                fullName__1108 = "." + name__1107;
            }
            else
            {
                fullName__1108 = name__1107;
            }
            t__1103.AddToken(TokenType.ComponentOpen, fullName__1108, start__1104);
            tokenizeAttributes__430(t__1103);
            skipWhitespace__439(t__1103);
            if (t__1103.Matches("/>"))
            {
                t__1103.AdvanceBy(2);
                t___5657 = t__1103.Location();
                t__1103.AddToken(TokenType.TagSelfClose, "/>", t___5657);
            }
            else if (t__1103.Peek() == Chars.Gt)
            {
                t__1103.Advance();
                t___5661 = t__1103.Location();
                t__1103.AddToken(TokenType.TagEnd, ">", t___5661);
            }
        }
        internal static void tokenizeTag__426(Tokenizer t__1087)
        {
            Location t___5644;
            Location t___5648;
            {
                {
                    Location start__1089 = t__1087.Location();
                    t__1087.Advance();
                    int ? c__1090 = t__1087.Peek();
                    if (c__1090 == Chars.Slash)
                    {
                        t__1087.Advance();
                        tokenizeClosingTag__427(t__1087, start__1089);
                        goto fn__1088;
                    }
                    if (c__1090 == Chars.Colon)
                    {
                        t__1087.Advance();
                        tokenizeSlotOpen__428(t__1087, start__1089);
                        goto fn__1088;
                    }
                    if (c__1090 == Chars.Dot)
                    {
                        t__1087.Advance();
                        tokenizeComponentOpen__429(t__1087, start__1089, true);
                        goto fn__1088;
                    }
                    string name__1091 = readName__438(t__1087);
                    if (string.IsNullOrEmpty(name__1091))
                    {
                        t__1087.Error("Expected tag name after <");
                        goto fn__1088;
                    }
                    if (IsRemoteComponent(name__1091)) t__1087.AddToken(TokenType.ComponentOpen, name__1091, start__1089);
                    else t__1087.AddToken(TokenType.TagOpen, name__1091, start__1089);
                    tokenizeAttributes__430(t__1087);
                    skipWhitespace__439(t__1087);
                    if (t__1087.Matches("/>"))
                    {
                        t__1087.AdvanceBy(2);
                        t___5644 = t__1087.Location();
                        t__1087.AddToken(TokenType.TagSelfClose, "/>", t___5644);
                    }
                    else if (t__1087.Peek() == Chars.Gt)
                    {
                        t__1087.Advance();
                        t___5648 = t__1087.Location();
                        t__1087.AddToken(TokenType.TagEnd, ">", t___5648);
                    }
                    else t__1087.Error("Expected > or /> to close tag");
                }
                fn__1088:
                {
                }
            }
        }
        internal static void tokenizeText__425(Tokenizer t__1081)
        {
            bool t___3382;
            Location start__1083 = t__1081.Location();
            int startPos__1084 = t__1081.Pos;
            while (true)
            {
                if (t__1081.IsDone()) break;
                int ? c__1085 = t__1081.Peek();
                if (c__1085 == Chars.Lt)
                {
                    t___3382 = true;
                }
                else
                {
                    t___3382 = c__1085 == Chars.Lbrace;
                }
                if (t___3382) break;
                t__1081.Advance();
            }
            string value__1086 = t__1081.SliceFrom(startPos__1084);
            if (!string.IsNullOrEmpty(value__1086)) t__1081.AddToken(TokenType.Text, value__1086, start__1083);
        }
        internal static void tokenizeNext__424(Tokenizer t__1078)
        {
            {
                {
                    int ? c__1080 = t__1078.Peek();
                    if (c__1080 == null) goto fn__1079;
                    if (t__1078.Matches("<%"))
                    {
                        tokenizeEEx__435(t__1078);
                        goto fn__1079;
                    }
                    if (t__1078.Matches("<!--"))
                    {
                        tokenizeComment__437(t__1078);
                        goto fn__1079;
                    }
                    if (c__1080 == Chars.Lt)
                    {
                        tokenizeTag__426(t__1078);
                        goto fn__1079;
                    }
                    if (c__1080 == Chars.Lbrace)
                    {
                        tokenizeExpression__434(t__1078);
                        goto fn__1079;
                    }
                    tokenizeText__425(t__1078);
                }
                fn__1079:
                {
                }
            }
        }
        internal static void tokenizeAll__423(Tokenizer t__1076)
        {
            while (true)
            {
                if (t__1076.IsDone()) break;
                tokenizeNext__424(t__1076);
            }
            Location t___5607 = t__1076.Location();
            t__1076.AddToken(TokenType.Eof, "", t___5607);
        }
        public static G::IReadOnlyList<Token> Tokenize(string input__1073)
        {
            Tokenizer t__1075 = new Tokenizer(input__1073);
            tokenizeAll__423(t__1075);
            if (!(C::Listed.AsReadOnly(t__1075.Errors).Count == 0)) throw new S::Exception();
            return C::Listed.ToReadOnlyList(t__1075.Tokens);
        }
        internal static bool isClosingTag__390(Parser p__735, string tagName__736)
        {
            bool return__295;
            string t___5562;
            string t___5565;
            string t___5568;
            if (p__735.Check(TokenType.TagClose))
            {
                t___5562 = p__735.Current().Value;
                return__295 = t___5562 == tagName__736;
            }
            else if (p__735.Check(TokenType.ComponentClose))
            {
                t___5565 = p__735.Current().Value;
                return__295 = t___5565 == tagName__736;
            }
            else if (p__735.Check(TokenType.SlotClose))
            {
                t___5568 = p__735.Current().Value;
                return__295 = t___5568 == tagName__736;
            }
            else
            {
                return__295 = false;
            }
            return return__295;
        }
        internal static INode parseText__392(Parser p__742)
        {
            Token tok__744 = p__742.Advance();
            return new Text(tok__744.Value, tok__744.Span);
        }
        internal static INode parseExpression__399(Parser p__796)
        {
            string t___5552;
            Token startTok__798 = p__796.Advance();
            string code__799 = "";
            if (p__796.Check(TokenType.ExprContent))
            {
                t___5552 = p__796.Advance().Value;
                code__799 = t___5552;
            }
            p__796.Expect(TokenType.ExprClose);
            Span t___5554 = startTok__798.Span;
            return new Expression(code__799, t___5554);
        }
        internal static bool stringStartsWith__382(string s__658, string prefix__659)
        {
            bool return__276;
            int t___5547;
            int t___5548;
            {
                {
                    int si__661 = 0;
                    int pi__662 = 0;
                    while (true)
                    {
                        if (!C::StringUtil.HasIndex(prefix__659, pi__662)) break;
                        if (!C::StringUtil.HasIndex(s__658, si__661))
                        {
                            return__276 = false;
                            goto fn__660;
                        }
                        if (C::StringUtil.Get(s__658, si__661) != C::StringUtil.Get(prefix__659, pi__662))
                        {
                            return__276 = false;
                            goto fn__660;
                        }
                        t___5547 = C::StringUtil.Next(s__658, si__661);
                        si__661 = t___5547;
                        t___5548 = C::StringUtil.Next(prefix__659, pi__662);
                        pi__662 = t___5548;
                    }
                    return__276 = true;
                }
                fn__660:
                {
                }
            }
            return return__276;
        }
        internal static string stringSliceFromOffset__398(string s__791, int n__792)
        {
            int t___5540;
            int idx__794 = 0;
            int i__795 = 0;
            while (i__795 < n__792)
            {
                if (C::StringUtil.HasIndex(s__791, idx__794))
                {
                    t___5540 = C::StringUtil.Next(s__791, idx__794);
                    idx__794 = t___5540;
                }
                i__795 = i__795 + 1;
            }
            int t___5541 = s__791.Length;
            return C::StringUtil.Slice(s__791, idx__794, t___5541);
        }
        internal static G::IReadOnlyList<IAttribute> parseAttributes__397(Parser p__781)
        {
            bool t___5507;
            bool t___3264;
            Expression t___3267;
            Expression t___3280;
            G::IList<IAttribute> attrs__783 = new G::List<IAttribute>();
            while (true)
            {
                if (p__781.IsDone()) break;
                if (p__781.Check(TokenType.TagEnd))
                {
                    t___3264 = true;
                }
                else
                {
                    t___5507 = p__781.Check(TokenType.TagSelfClose);
                    t___3264 = t___5507;
                }
                if (t___3264) break;
                if (p__781.Check(TokenType.ExprOpen))
                {
                    t___3267 = (Expression) parseExpression__399(p__781);
                    Expression expr__784 = t___3267;
                    C::Listed.Add(attrs__783, new SpreadAttribute(expr__784, expr__784.Span));
                    continue;
                }
                if (p__781.Check(TokenType.AttrName))
                {
                    Token nameTok__785 = p__781.Advance();
                    string name__786 = nameTok__785.Value;
                    bool isSpecial__787 = stringStartsWith__382(name__786, ":");
                    if (p__781.Check(TokenType.AttrEquals))
                    {
                        p__781.Advance();
                        if (p__781.Check(TokenType.ExprOpen))
                        {
                            t___3280 = (Expression) parseExpression__399(p__781);
                            Expression expr__788 = t___3280;
                            if (isSpecial__787)
                            {
                                string kindName__789 = stringSliceFromOffset__398(name__786, 1);
                                C::Listed.Add(attrs__783, new SpecialAttribute(kindName__789, expr__788, nameTok__785.Span));
                            }
                            else C::Listed.Add(attrs__783, new DynamicAttribute(name__786, expr__788, nameTok__785.Span));
                        }
                        else if (p__781.Check(TokenType.AttrValue))
                        {
                            Token valTok__790 = p__781.Advance();
                            C::Listed.Add(attrs__783, new StaticAttribute(name__786, valTok__790.Value, nameTok__785.Span));
                        }
                        else p__781.Error("Expected attribute value");
                    }
                    else C::Listed.Add(attrs__783, new StaticAttribute(name__786, "true", nameTok__785.Span));
                }
                else break;
            }
            return C::Listed.ToReadOnlyList(attrs__783);
        }
        internal static INode parseElement__393(Parser p__745)
        {
            INode return__298;
            Span t___5490;
            Span t___5494;
            string t___5499;
            Span t___5502;
            G::IReadOnlyList<INode> t___3246;
            G::IReadOnlyList<INode> t___3251;
            {
                {
                    Token startTok__747 = p__745.Advance();
                    string tagName__748 = startTok__747.Value;
                    G::IReadOnlyList<IAttribute> attrs__749;
                    attrs__749 = parseAttributes__397(p__745);
                    if (p__745.Check(TokenType.TagSelfClose))
                    {
                        p__745.Advance();
                        t___3246 = C::Listed.CreateReadOnlyList<INode>();
                        t___5490 = startTok__747.Span;
                        return__298 = new Element(tagName__748, attrs__749, t___3246, true, t___5490);
                        goto fn__746;
                    }
                    p__745.Expect(TokenType.TagEnd);
                    if (IsVoidElement(tagName__748))
                    {
                        t___3251 = C::Listed.CreateReadOnlyList<INode>();
                        t___5494 = startTok__747.Span;
                        return__298 = new Element(tagName__748, attrs__749, t___3251, true, t___5494);
                        goto fn__746;
                    }
                    G::IReadOnlyList<INode> children__750;
                    children__750 = parseChildren__389(p__745, tagName__748);
                    if (p__745.Check(TokenType.TagClose))
                    {
                        Token closeTok__751 = p__745.Advance();
                        if (closeTok__751.Value != tagName__748)
                        {
                            t___5499 = closeTok__751.Value;
                            p__745.Error("Mismatched closing tag: expected </" + tagName__748 + ">, got </" + t___5499 + ">");
                        }
                    }
                    else p__745.Error("Expected closing tag </" + tagName__748 + ">");
                    t___5502 = startTok__747.Span;
                    return__298 = new Element(tagName__748, attrs__749, children__750, false, t___5502);
                }
                fn__746:
                {
                }
            }
            return return__298;
        }
        internal static INode parseSlot__396(Parser p__772)
        {
            INode return__305;
            Span t___5475;
            string t___5481;
            Span t___5484;
            G::IReadOnlyList<INode> t___3228;
            {
                {
                    Token startTok__774 = p__772.Advance();
                    string name__775 = startTok__774.Value;
                    G::IReadOnlyList<IAttribute> attrs__776;
                    attrs__776 = parseAttributes__397(p__772);
                    string ? letBinding__777 = null;
                    void fn__5468(IAttribute attr__778)
                    {
                        Expression t___5466;
                        SpecialAttribute t___3221;
                        if (attr__778 is SpecialAttribute)
                        {
                            t___3221 = (SpecialAttribute) attr__778;
                            if (t___3221.Kind == "let")
                            {
                                t___5466 = t___3221.Expression;
                                letBinding__777 = t___5466.Code;
                            }
                        }
                    }
                    C::Listed.ForEach(attrs__776, (S::Action<IAttribute>) fn__5468);
                    if (p__772.Check(TokenType.TagSelfClose))
                    {
                        p__772.Advance();
                        t___3228 = C::Listed.CreateReadOnlyList<INode>();
                        t___5475 = startTok__774.Span;
                        return__305 = new Slot(name__775, attrs__776, t___3228, letBinding__777, t___5475);
                        goto fn__773;
                    }
                    p__772.Expect(TokenType.TagEnd);
                    G::IReadOnlyList<INode> children__779;
                    children__779 = parseChildren__389(p__772, null);
                    if (p__772.Check(TokenType.SlotClose))
                    {
                        Token closeTok__780 = p__772.Advance();
                        if (closeTok__780.Value != name__775)
                        {
                            t___5481 = closeTok__780.Value;
                            p__772.Error("Mismatched slot close: expected </:" + name__775 + ">, got </:" + t___5481 + ">");
                        }
                    }
                    else p__772.Error("Expected closing tag for slot " + name__775);
                    t___5484 = startTok__774.Span;
                    return__305 = new Slot(name__775, attrs__776, children__779, letBinding__777, t___5484);
                }
                fn__773:
                {
                }
            }
            return return__305;
        }
        internal static ComponentBodyResult parseComponentBody__395(Parser p__766, string componentName__767)
        {
            INode t___3209;
            Slot t___3210;
            INode ? t___3213;
            G::IList<INode> children__769 = new G::List<INode>();
            G::IList<Slot> slots__770 = new G::List<Slot>();
            while (true)
            {
                if (p__766.IsDone()) break;
                if (p__766.Check(TokenType.ComponentClose)) break;
                if (p__766.Check(TokenType.SlotOpen))
                {
                    t___3209 = parseSlot__396(p__766);
                    t___3210 = (Slot) t___3209;
                    C::Listed.Add(slots__770, t___3210);
                    continue;
                }
                t___3213 = parseNode__391(p__766);
                INode ? node__771 = t___3213;
                if (!(node__771 == null)) C::Listed.Add(children__769, node__771!);
            }
            return new ComponentBodyResult(C::Listed.ToReadOnlyList(children__769), C::Listed.ToReadOnlyList(slots__770));
        }
        internal static INode parseComponent__394(Parser p__752)
        {
            INode return__299;
            Span t___5441;
            string t___5449;
            Span t___5452;
            G::IReadOnlyList<INode> t___3191;
            G::IReadOnlyList<Slot> t___3192;
            ComponentBodyResult t___3195;
            {
                {
                    Token startTok__754 = p__752.Advance();
                    string name__755 = startTok__754.Value;
                    ComponentType compType__756;
                    if (stringStartsWith__382(name__755, "."))
                    {
                        compType__756 = ComponentType.Local;
                    }
                    else
                    {
                        compType__756 = ComponentType.Remote;
                    }
                    G::IReadOnlyList<IAttribute> attrs__757;
                    attrs__757 = parseAttributes__397(p__752);
                    if (p__752.Check(TokenType.TagSelfClose))
                    {
                        p__752.Advance();
                        t___3191 = C::Listed.CreateReadOnlyList<INode>();
                        t___3192 = C::Listed.CreateReadOnlyList<Slot>();
                        t___5441 = startTok__754.Span;
                        return__299 = new Component(compType__756, name__755, attrs__757, t___3191, t___3192, t___5441);
                        goto fn__753;
                    }
                    p__752.Expect(TokenType.TagEnd);
                    t___3195 = parseComponentBody__395(p__752, name__755);
                    G::IReadOnlyList<INode> children__758 = t___3195.Children;
                    G::IReadOnlyList<Slot> slots__759 = t___3195.Slots;
                    if (p__752.Check(TokenType.ComponentClose))
                    {
                        Token closeTok__760 = p__752.Advance();
                        if (closeTok__760.Value != name__755)
                        {
                            t___5449 = closeTok__760.Value;
                            p__752.Error("Mismatched component close: expected </" + name__755 + ">, got </" + t___5449 + ">");
                        }
                    }
                    else p__752.Error("Expected closing tag for component " + name__755);
                    t___5452 = startTok__754.Span;
                    return__299 = new Component(compType__756, name__755, attrs__757, children__758, slots__759, t___5452);
                }
                fn__753:
                {
                }
            }
            return return__299;
        }
        internal static string stringTrim__387(string s__683)
        {
            string return__281;
            int t___5428;
            int t___5429;
            int startIdx__685 = 0;
            int t___5425 = s__683.Length;
            int endIdx__686 = t___5425;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__683, startIdx__685)) break;
                int c__687 = C::StringUtil.Get(s__683, startIdx__685);
                if (!IsWhitespace(c__687)) break;
                t___5428 = C::StringUtil.Next(s__683, startIdx__685);
                startIdx__685 = t___5428;
            }
            while (true)
            {
                t___5429 = C::StringUtil.Prev(s__683, endIdx__686);
                if (!C::StringUtil.HasIndex(s__683, t___5429)) break;
                int prevIdx__688 = C::StringUtil.Prev(s__683, endIdx__686);
                if (!C::StringUtil.HasIndex(s__683, prevIdx__688)) break;
                int c__689 = C::StringUtil.Get(s__683, prevIdx__688);
                if (!IsWhitespace(c__689)) break;
                endIdx__686 = prevIdx__688;
            }
            if (!C::StringUtil.HasIndex(s__683, startIdx__685))
            {
                return__281 = "";
            }
            else
            {
                return__281 = C::StringUtil.Slice(s__683, startIdx__685, endIdx__686);
            }
            return return__281;
        }
        internal static bool isBlockStart__401(string code__805)
        {
            bool return__310;
            string trimmed__807 = stringTrim__387(code__805);
            if (stringStartsWith__382(trimmed__807, "if "))
            {
                return__310 = true;
            }
            else if (stringStartsWith__382(trimmed__807, "case "))
            {
                return__310 = true;
            }
            else if (stringStartsWith__382(trimmed__807, "cond "))
            {
                return__310 = true;
            }
            else if (stringStartsWith__382(trimmed__807, "for "))
            {
                return__310 = true;
            }
            else
            {
                return__310 = stringStartsWith__382(trimmed__807, "unless ");
            }
            return return__310;
        }
        internal static G::IReadOnlyList<string> splitFirstWord__388(string s__690)
        {
            G::IReadOnlyList<string> return__282;
            string t___5416;
            int t___5418;
            {
                {
                    string trimmed__692 = stringTrim__387(s__690);
                    int idx__693 = 0;
                    while (true)
                    {
                        if (!C::StringUtil.HasIndex(trimmed__692, idx__693)) break;
                        if (C::StringUtil.Get(trimmed__692, idx__693) == Chars.Space)
                        {
                            string first__694 = C::StringUtil.Slice(trimmed__692, 0, idx__693);
                            t___5416 = C::StringUtil.Slice(trimmed__692, C::StringUtil.Next(trimmed__692, idx__693), trimmed__692.Length);
                            string rest__695 = stringTrim__387(t___5416);
                            return__282 = C::Listed.CreateReadOnlyList<string>(first__694, rest__695);
                            goto fn__691;
                        }
                        t___5418 = C::StringUtil.Next(trimmed__692, idx__693);
                        idx__693 = t___5418;
                    }
                    return__282 = C::Listed.CreateReadOnlyList<string>(trimmed__692);
                }
                fn__691:
                {
                }
            }
            return return__282;
        }
        internal static bool stringEndsWith__383(string s__663, string suffix__664)
        {
            bool return__277;
            int t___5400;
            int t___5401;
            int t___5402;
            int t___5404;
            int t___5405;
            int t___5407;
            {
                {
                    t___5400 = s__663.Length;
                    int si__666 = t___5400;
                    t___5401 = suffix__664.Length;
                    int sui__667 = t___5401;
                    while (true)
                    {
                        t___5402 = C::StringUtil.Prev(suffix__664, sui__667);
                        if (!C::StringUtil.HasIndex(suffix__664, t___5402)) break;
                        t___5404 = C::StringUtil.Prev(suffix__664, sui__667);
                        sui__667 = t___5404;
                        t___5405 = C::StringUtil.Prev(s__663, si__666);
                        if (!C::StringUtil.HasIndex(s__663, t___5405))
                        {
                            return__277 = false;
                            goto fn__665;
                        }
                        t___5407 = C::StringUtil.Prev(s__663, si__666);
                        si__666 = t___5407;
                        if (C::StringUtil.Get(s__663, si__666) != C::StringUtil.Get(suffix__664, sui__667))
                        {
                            return__277 = false;
                            goto fn__665;
                        }
                    }
                    return__277 = true;
                }
                fn__665:
                {
                }
            }
            return return__277;
        }
        internal static string stringDropLast__386(string s__678, int n__679)
        {
            int t___5396;
            int t___5398;
            int t___5395 = s__678.Length;
            int endIdx__681 = t___5395;
            int i__682 = 0;
            while (i__682 < n__679)
            {
                t___5396 = C::StringUtil.Prev(s__678, endIdx__681);
                if (C::StringUtil.HasIndex(s__678, t___5396))
                {
                    t___5398 = C::StringUtil.Prev(s__678, endIdx__681);
                    endIdx__681 = t___5398;
                }
                i__682 = i__682 + 1;
            }
            return C::StringUtil.Slice(s__678, 0, endIdx__681);
        }
        internal static bool stringContains__384(string s__668, string sub__669)
        {
            bool return__278;
            int t___5390;
            int t___5391;
            int t___5392;
            int t___5393;
            int t___5394;
            bool t___3134;
            {
                {
                    if (string.IsNullOrEmpty(sub__669))
                    {
                        return__278 = true;
                        goto fn__670;
                    }
                    int si__671 = 0;
                    while (true)
                    {
                        if (!C::StringUtil.HasIndex(s__668, si__671)) break;
                        int sj__672 = si__671;
                        int subj__673 = 0;
                        bool matched__674 = true;
                        while (true)
                        {
                            if (!C::StringUtil.HasIndex(sub__669, subj__673)) break;
                            if (!C::StringUtil.HasIndex(s__668, sj__672))
                            {
                                t___3134 = true;
                            }
                            else
                            {
                                t___5390 = C::StringUtil.Get(s__668, sj__672);
                                t___5391 = C::StringUtil.Get(sub__669, subj__673);
                                t___3134 = t___5390 != t___5391;
                            }
                            if (t___3134)
                            {
                                matched__674 = false;
                                break;
                            }
                            t___5392 = C::StringUtil.Next(s__668, sj__672);
                            sj__672 = t___5392;
                            t___5393 = C::StringUtil.Next(sub__669, subj__673);
                            subj__673 = t___5393;
                        }
                        if (matched__674)
                        {
                            return__278 = true;
                            goto fn__670;
                        }
                        t___5394 = C::StringUtil.Next(s__668, si__671);
                        si__671 = t___5394;
                    }
                    return__278 = false;
                }
                fn__670:
                {
                }
            }
            return return__278;
        }
        internal static bool isBlockClause__403(Parser p__821)
        {
            bool return__312;
            string t___5383;
            {
                {
                    if (p__821.Pos + 1 < p__821.Tokens.Count)
                    {
                        Token nextTok__823 = p__821.Tokens[p__821.Pos + 1];
                        if (nextTok__823.TokenType.Kind == "eex_content")
                        {
                            t___5383 = nextTok__823.Value;
                            string code__824 = stringTrim__387(t___5383);
                            if (code__824 == "end")
                            {
                                return__312 = true;
                            }
                            else if (code__824 == "else")
                            {
                                return__312 = true;
                            }
                            else
                            {
                                return__312 = stringContains__384(code__824, "->");
                            }
                            goto fn__822;
                        }
                    }
                    return__312 = false;
                }
                fn__822:
                {
                }
            }
            return return__312;
        }
        internal static G::IReadOnlyList<INode> parseEExBlockBody__404(Parser p__825, string blockType__826)
        {
            bool t___5370;
            bool t___3110;
            INode ? t___3112;
            G::IList<INode> children__828 = new G::List<INode>();
            while (true)
            {
                if (p__825.IsDone()) break;
                if (p__825.Check(TokenType.EExOpen))
                {
                    t___3110 = true;
                }
                else
                {
                    t___5370 = p__825.Check(TokenType.EExOutput);
                    t___3110 = t___5370;
                }
                if (t___3110) if (isBlockClause__403(p__825)) break;
                t___3112 = parseNode__391(p__825);
                INode ? node__829 = t___3112;
                if (!(node__829 == null)) C::Listed.Add(children__828, node__829!);
            }
            return C::Listed.ToReadOnlyList(children__828);
        }
        internal static INode parseEExBlock__402(Parser p__808, string startCode__809, Span ? span__810)
        {
            string t___5342;
            string t___5344;
            bool t___5350;
            string t___5356;
            string t___5357;
            string t___3079;
            bool t___3089;
            G::IReadOnlyList<INode> t___3098;
            G::IReadOnlyList<INode> t___3101;
            string t___5338 = stringTrim__387(startCode__809);
            G::IReadOnlyList<string> parts__812 = splitFirstWord__388(t___5338);
            string blockType__813 = parts__812[0];
            if (parts__812.Count > 1)
            {
                t___5342 = parts__812[1];
                t___3079 = t___5342;
            }
            else
            {
                t___3079 = "";
            }
            string expression__814 = t___3079;
            if (stringEndsWith__383(expression__814, " do"))
            {
                t___5344 = stringDropLast__386(expression__814, 3);
                expression__814 = t___5344;
            }
            G::IList<EExClause> clauses__815 = new G::List<EExClause>();
            G::IReadOnlyList<INode> doChildren__816;
            doChildren__816 = parseEExBlockBody__404(p__808, blockType__813);
            C::Listed.Add(clauses__815, new EExClause("do", null, doChildren__816, span__810));
            while (true)
            {
                if (p__808.IsDone()) break;
                if (p__808.Check(TokenType.EExOpen))
                {
                    t___3089 = true;
                }
                else
                {
                    t___5350 = p__808.Check(TokenType.EExOutput);
                    t___3089 = t___5350;
                }
                if (t___3089)
                {
                    Token tok__817 = p__808.Current();
                    if (isBlockClause__403(p__808))
                    {
                        p__808.Advance();
                        string clauseCode__818 = "";
                        if (p__808.Check(TokenType.EExContent))
                        {
                            t___5356 = p__808.Advance().Value;
                            t___5357 = stringTrim__387(t___5356);
                            clauseCode__818 = t___5357;
                        }
                        p__808.Expect(TokenType.EExClose);
                        if (clauseCode__818 == "end")
                        {
                            C::Listed.Add(clauses__815, new EExClause("end", null, C::Listed.CreateReadOnlyList<INode>(), span__810));
                            break;
                        }
                        else if (clauseCode__818 == "else")
                        {
                            t___3098 = parseEExBlockBody__404(p__808, blockType__813);
                            G::IReadOnlyList<INode> elseChildren__819 = t___3098;
                            C::Listed.Add(clauses__815, new EExClause("else", null, elseChildren__819, span__810));
                        }
                        else
                        {
                            t___3101 = parseEExBlockBody__404(p__808, blockType__813);
                            G::IReadOnlyList<INode> clauseChildren__820 = t___3101;
                            C::Listed.Add(clauses__815, new EExClause("->", clauseCode__818, clauseChildren__820, span__810));
                        }
                    }
                    else break;
                }
                else break;
            }
            G::IReadOnlyList<EExClause> t___5365 = C::Listed.ToReadOnlyList(clauses__815);
            return new EExBlock(blockType__813, expression__814, t___5365, span__810);
        }
        internal static INode parseEEx__400(Parser p__800, EExType eexType__801)
        {
            INode return__309;
            string t___5332;
            Span t___5335;
            Span t___5336;
            {
                {
                    Token startTok__803 = p__800.Advance();
                    string code__804 = "";
                    if (p__800.Check(TokenType.EExContent))
                    {
                        t___5332 = p__800.Advance().Value;
                        code__804 = t___5332;
                    }
                    p__800.Expect(TokenType.EExClose);
                    if (isBlockStart__401(code__804))
                    {
                        t___5335 = startTok__803.Span;
                        return__309 = parseEExBlock__402(p__800, code__804, t___5335);
                        goto fn__802;
                    }
                    t___5336 = startTok__803.Span;
                    return__309 = new EEx(eexType__801, code__804, t___5336);
                }
                fn__802:
                {
                }
            }
            return return__309;
        }
        internal static INode parseComment__405(Parser p__830)
        {
            string t___5325;
            Token startTok__832 = p__830.Advance();
            string content__833 = "";
            if (p__830.Check(TokenType.CommentContent))
            {
                t___5325 = p__830.Advance().Value;
                content__833 = t___5325;
            }
            p__830.Expect(TokenType.CommentClose);
            Span t___5327 = startTok__832.Span;
            return new Comment(content__833, t___5327);
        }
        public static Document ParseTokens(G::IReadOnlyList<Token> tokenList__726)
        {
            Parser p__728 = new Parser(tokenList__726);
            G::IReadOnlyList<INode> children__729;
            children__729 = parseChildren__389(p__728, null);
            if (!(C::Listed.AsReadOnly(p__728.Errors).Count == 0)) throw new S::Exception();
            return new Document(children__729, null);
        }
        public static Document Parse(string input__723)
        {
            G::IReadOnlyList<Token> tokenList__725;
            tokenList__725 = Tokenize(input__723);
            return ParseTokens(tokenList__725);
        }
        public static Document ParseTemplate(string input__643)
        {
            return Parse(input__643);
        }
        public static G::IReadOnlyList<Token> TokenizeTemplate(string input__645)
        {
            return Tokenize(input__645);
        }
        internal static string escapeHtml__415(string s__886)
        {
            int t___5301;
            T::StringBuilder out__888 = new T::StringBuilder();
            int idx__889 = 0;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__886, idx__889)) break;
                int c__890 = C::StringUtil.Get(s__886, idx__889);
                if (c__890 == RenderChars.Amp) out__888.Append("&amp;");
                else if (c__890 == RenderChars.Lt) out__888.Append("&lt;");
                else if (c__890 == RenderChars.Gt) out__888.Append("&gt;");
                else
                {
                    try
                    {
                        C::StringUtil.AppendCodePoint(out__888, c__890);
                    }
                    catch
                    {
                    }
                }
                t___5301 = C::StringUtil.Next(s__886, idx__889);
                idx__889 = t___5301;
            }
            return out__888.ToString();
        }
        internal static string escapeAttr__416(string s__891)
        {
            int t___5293;
            T::StringBuilder out__893 = new T::StringBuilder();
            int idx__894 = 0;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__891, idx__894)) break;
                int c__895 = C::StringUtil.Get(s__891, idx__894);
                if (c__895 == RenderChars.Amp) out__893.Append("&amp;");
                else if (c__895 == RenderChars.Dquote) out__893.Append("&quot;");
                else if (c__895 == RenderChars.Lt) out__893.Append("&lt;");
                else if (c__895 == RenderChars.Gt) out__893.Append("&gt;");
                else
                {
                    try
                    {
                        C::StringUtil.AppendCodePoint(out__893, c__895);
                    }
                    catch
                    {
                    }
                }
                t___5293 = C::StringUtil.Next(s__891, idx__894);
                idx__894 = t___5293;
            }
            return out__893.ToString();
        }
        internal static void renderAttributes__410(G::IReadOnlyList<IAttribute> attrs__863, T::StringBuilder out__864)
        {
            void fn__5283(IAttribute attr__866)
            {
                string t___5253;
                string t___5256;
                string t___5257;
                string t___5261;
                string t___5265;
                string t___5271;
                string t___5276;
                string t___5280;
                StaticAttribute t___3009;
                DynamicAttribute t___3010;
                SpreadAttribute t___3011;
                SpecialAttribute t___3012;
                out__864.Append(" ");
                if (attr__866 is StaticAttribute)
                {
                    t___3009 = (StaticAttribute) attr__866;
                    t___5253 = t___3009.Name;
                    out__864.Append(t___5253);
                    out__864.Append("=\u0022");
                    t___5256 = t___3009.Value;
                    t___5257 = escapeAttr__416(t___5256);
                    out__864.Append(t___5257);
                    out__864.Append("\u0022");
                }
                else if (attr__866 is DynamicAttribute)
                {
                    t___3010 = (DynamicAttribute) attr__866;
                    t___5261 = t___3010.Name;
                    out__864.Append(t___5261);
                    out__864.Append("={");
                    t___5265 = t___3010.Expression.Code;
                    out__864.Append(t___5265);
                    out__864.Append("}");
                }
                else if (attr__866 is SpreadAttribute)
                {
                    t___3011 = (SpreadAttribute) attr__866;
                    out__864.Append("{");
                    t___5271 = t___3011.Expression.Code;
                    out__864.Append(t___5271);
                    out__864.Append("}");
                }
                else if (attr__866 is SpecialAttribute)
                {
                    t___3012 = (SpecialAttribute) attr__866;
                    out__864.Append(":");
                    t___5276 = t___3012.Kind;
                    out__864.Append(t___5276);
                    out__864.Append("={");
                    t___5280 = t___3012.Expression.Code;
                    out__864.Append(t___5280);
                    out__864.Append("}");
                }
            }
            C::Listed.ForEach(attrs__863, (S::Action<IAttribute>) fn__5283);
        }
        internal static void renderElement__407(Element el__850, T::StringBuilder out__851)
        {
            string t___5235;
            G::IReadOnlyList<IAttribute> t___5237;
            bool t___5241;
            G::IReadOnlyList<INode> t___5244;
            string t___5248;
            bool t___2974;
            {
                {
                    out__851.Append("<");
                    t___5235 = el__850.Tag;
                    out__851.Append(t___5235);
                    t___5237 = el__850.Attributes;
                    renderAttributes__410(t___5237, out__851);
                    if (el__850.SelfClosing)
                    {
                        t___2974 = true;
                    }
                    else
                    {
                        t___5241 = IsVoidElement(el__850.Tag);
                        t___2974 = t___5241;
                    }
                    if (t___2974)
                    {
                        out__851.Append(" />");
                        goto fn__852;
                    }
                    out__851.Append(">");
                    t___5244 = el__850.Children;
                    void fn__5233(INode child__853)
                    {
                        renderNode__406(child__853, out__851);
                    }
                    C::Listed.ForEach(t___5244, (S::Action<INode>) fn__5233);
                    out__851.Append("</");
                    t___5248 = el__850.Tag;
                    out__851.Append(t___5248);
                    out__851.Append(">");
                }
                fn__852:
                {
                }
            }
        }
        internal static void renderSlot__409(Slot slot__859, T::StringBuilder out__860)
        {
            string t___5217;
            G::IReadOnlyList<IAttribute> t___5219;
            G::IReadOnlyList<INode> t___5225;
            string t___5229;
            {
                {
                    out__860.Append("<:");
                    t___5217 = slot__859.Name;
                    out__860.Append(t___5217);
                    t___5219 = slot__859.Attributes;
                    renderAttributes__410(t___5219, out__860);
                    if (slot__859.Children.Count == 0)
                    {
                        out__860.Append(" />");
                        goto fn__861;
                    }
                    out__860.Append(">");
                    t___5225 = slot__859.Children;
                    void fn__5215(INode child__862)
                    {
                        renderNode__406(child__862, out__860);
                    }
                    C::Listed.ForEach(t___5225, (S::Action<INode>) fn__5215);
                    out__860.Append("</:");
                    t___5229 = slot__859.Name;
                    out__860.Append(t___5229);
                    out__860.Append(">");
                }
                fn__861:
                {
                }
            }
        }
        internal static void renderComponent__408(Component comp__854, T::StringBuilder out__855)
        {
            string t___5194;
            G::IReadOnlyList<IAttribute> t___5196;
            int t___5201;
            G::IReadOnlyList<INode> t___5204;
            G::IReadOnlyList<Slot> t___5207;
            string t___5211;
            bool t___2944;
            {
                {
                    out__855.Append("<");
                    t___5194 = comp__854.Name;
                    out__855.Append(t___5194);
                    t___5196 = comp__854.Attributes;
                    renderAttributes__410(t___5196, out__855);
                    if (comp__854.Children.Count == 0)
                    {
                        t___5201 = comp__854.Slots.Count;
                        t___2944 = t___5201 == 0;
                    }
                    else
                    {
                        t___2944 = false;
                    }
                    if (t___2944)
                    {
                        out__855.Append(" />");
                        goto fn__856;
                    }
                    out__855.Append(">");
                    t___5204 = comp__854.Children;
                    void fn__5192(INode child__857)
                    {
                        renderNode__406(child__857, out__855);
                    }
                    C::Listed.ForEach(t___5204, (S::Action<INode>) fn__5192);
                    t___5207 = comp__854.Slots;
                    void fn__5191(Slot slot__858)
                    {
                        renderSlot__409(slot__858, out__855);
                    }
                    C::Listed.ForEach(t___5207, (S::Action<Slot>) fn__5191);
                    out__855.Append("</");
                    t___5211 = comp__854.Name;
                    out__855.Append(t___5211);
                    out__855.Append(">");
                }
                fn__856:
                {
                }
            }
        }
        internal static void renderExpression__411(Expression expr__867, T::StringBuilder out__868)
        {
            out__868.Append("{");
            string t___5186 = expr__867.Code;
            out__868.Append(t___5186);
            out__868.Append("}");
        }
        internal static void renderEEx__412(EEx eex__870, T::StringBuilder out__871)
        {
            string t___5174;
            string t___5178;
            string t___5182;
            string kind__873 = eex__870.EexType.Kind;
            if (kind__873 == "output")
            {
                out__871.Append("<%= ");
                t___5174 = eex__870.Code;
                out__871.Append(t___5174);
                out__871.Append(" %>");
            }
            else if (kind__873 == "comment")
            {
                out__871.Append("<%# ");
                t___5178 = eex__870.Code;
                out__871.Append(t___5178);
                out__871.Append(" %>");
            }
            else
            {
                out__871.Append("<% ");
                t___5182 = eex__870.Code;
                out__871.Append(t___5182);
                out__871.Append(" %>");
            }
        }
        internal static void renderEExBlock__413(EExBlock block__874, T::StringBuilder out__875)
        {
            out__875.Append("<%= ");
            string t___5162 = block__874.BlockType;
            out__875.Append(t___5162);
            out__875.Append(" ");
            string t___5165 = block__874.Expression;
            out__875.Append(t___5165);
            out__875.Append(" do %>");
            G::IReadOnlyList<EExClause> t___5168 = block__874.Clauses;
            void fn__5160(EExClause clause__877)
            {
                G::IReadOnlyList<INode> t___5144;
                G::IReadOnlyList<INode> t___5148;
                bool t___5154;
                G::IReadOnlyList<INode> t___5157;
                string t___2907;
                string ctype__878 = clause__877.ClauseType;
                if (ctype__878 == "do")
                {
                    t___5144 = clause__877.Children;
                    void fn__5142(INode child__879)
                    {
                        renderNode__406(child__879, out__875);
                    }
                    C::Listed.ForEach(t___5144, (S::Action<INode>) fn__5142);
                }
                else if (ctype__878 == "else")
                {
                    out__875.Append("<% else %>");
                    t___5148 = clause__877.Children;
                    void fn__5141(INode child__880)
                    {
                        renderNode__406(child__880, out__875);
                    }
                    C::Listed.ForEach(t___5148, (S::Action<INode>) fn__5141);
                }
                else if (ctype__878 == "end") out__875.Append("<% end %>");
                else
                {
                    out__875.Append("<% ");
                    string ? expr__881 = clause__877.Expression;
                    if (!(expr__881 == null))
                    {
                        t___5154 = expr__881 != null;
                    }
                    else
                    {
                        t___5154 = false;
                    }
                    if (t___5154)
                    {
                        if (expr__881 == null) throw new S::Exception();
                        else
                        {
                            t___2907 = expr__881!;
                        }
                        out__875.Append(t___2907);
                    }
                    out__875.Append(" %>");
                    t___5157 = clause__877.Children;
                    void fn__5140(INode child__882)
                    {
                        renderNode__406(child__882, out__875);
                    }
                    C::Listed.ForEach(t___5157, (S::Action<INode>) fn__5140);
                }
            }
            C::Listed.ForEach(t___5168, (S::Action<EExClause>) fn__5160);
        }
        internal static void renderComment__414(Comment comment__883, T::StringBuilder out__884)
        {
            out__884.Append("<!-- ");
            string t___5134 = comment__883.Content;
            out__884.Append(t___5134);
            out__884.Append(" -->");
        }
        public static string RenderHtml(Document doc__843)
        {
            T::StringBuilder out__845 = new T::StringBuilder();
            G::IReadOnlyList<INode> t___5111 = doc__843.Children;
            void fn__5109(INode child__846)
            {
                renderNode__406(child__846, out__845);
            }
            C::Listed.ForEach(t___5111, (S::Action<INode>) fn__5109);
            return out__845.ToString();
        }
        public static string RenderToHtml(Document doc__647)
        {
            return RenderHtml(doc__647);
        }
        internal static string escapeNewlines__418(string s__912)
        {
            int t___5105;
            T::StringBuilder out__914 = new T::StringBuilder();
            int idx__915 = 0;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__912, idx__915)) break;
                int c__916 = C::StringUtil.Get(s__912, idx__915);
                if (c__916 == RenderChars.Newline) out__914.Append("\\n");
                else if (c__916 == RenderChars.Cr) out__914.Append("\\r");
                else if (c__916 == RenderChars.Tab) out__914.Append("\\t");
                else
                {
                    try
                    {
                        C::StringUtil.AppendCodePoint(out__914, c__916);
                    }
                    catch
                    {
                    }
                }
                t___5105 = C::StringUtil.Next(s__912, idx__915);
                idx__915 = t___5105;
            }
            return out__914.ToString();
        }
        internal static void renderDebugAttr__419(IAttribute attr__917, T::StringBuilder out__918, string indent__919)
        {
            string t___5069;
            string t___5072;
            string t___5076;
            string t___5080;
            string t___5086;
            string t___5091;
            string t___5095;
            StaticAttribute t___2852;
            DynamicAttribute t___2853;
            SpreadAttribute t___2854;
            SpecialAttribute t___2855;
            out__918.Append(indent__919);
            out__918.Append("Attr: ");
            if (attr__917 is StaticAttribute)
            {
                t___2852 = (StaticAttribute) attr__917;
                t___5069 = t___2852.Name;
                out__918.Append(t___5069);
                out__918.Append("=\u0022");
                t___5072 = t___2852.Value;
                out__918.Append(t___5072);
                out__918.Append("\u0022");
            }
            else if (attr__917 is DynamicAttribute)
            {
                t___2853 = (DynamicAttribute) attr__917;
                t___5076 = t___2853.Name;
                out__918.Append(t___5076);
                out__918.Append("={");
                t___5080 = t___2853.Expression.Code;
                out__918.Append(t___5080);
                out__918.Append("}");
            }
            else if (attr__917 is SpreadAttribute)
            {
                t___2854 = (SpreadAttribute) attr__917;
                out__918.Append("{");
                t___5086 = t___2854.Expression.Code;
                out__918.Append(t___5086);
                out__918.Append("}");
            }
            else if (attr__917 is SpecialAttribute)
            {
                t___2855 = (SpecialAttribute) attr__917;
                out__918.Append(":");
                t___5091 = t___2855.Kind;
                out__918.Append(t___5091);
                out__918.Append("={");
                t___5095 = t___2855.Expression.Code;
                out__918.Append(t___5095);
                out__918.Append("}");
            }
            out__918.Append("\n");
        }
        internal static void renderDebugNode__417(INode node__900, T::StringBuilder out__901, string indent__902)
        {
            string t___4998;
            string t___4999;
            string t___5004;
            G::IReadOnlyList<IAttribute> t___5007;
            G::IReadOnlyList<INode> t___5010;
            string t___5015;
            G::IReadOnlyList<IAttribute> t___5018;
            G::IReadOnlyList<INode> t___5021;
            G::IReadOnlyList<Slot> t___5024;
            string t___5029;
            G::IReadOnlyList<INode> t___5032;
            string t___5037;
            string t___5043;
            string t___5046;
            string t___5051;
            string t___5054;
            G::IReadOnlyList<EExClause> t___5057;
            string t___5062;
            Text t___2816;
            Element t___2817;
            Component t___2818;
            Slot t___2819;
            Expression t___2820;
            EEx t___2821;
            EExBlock t___2822;
            Comment t___2823;
            out__901.Append(indent__902);
            if (node__900 is Text)
            {
                t___2816 = (Text) node__900;
                out__901.Append("Text: \u0022");
                t___4998 = t___2816.Content;
                t___4999 = escapeNewlines__418(t___4998);
                out__901.Append(t___4999);
                out__901.Append("\u0022\n");
            }
            else if (node__900 is Element)
            {
                t___2817 = (Element) node__900;
                out__901.Append("Element: <");
                t___5004 = t___2817.Tag;
                out__901.Append(t___5004);
                out__901.Append(">\n");
                t___5007 = t___2817.Attributes;
                void fn__4994(IAttribute attr__904)
                {
                    renderDebugAttr__419(attr__904, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5007, (S::Action<IAttribute>) fn__4994);
                t___5010 = t___2817.Children;
                void fn__4993(INode child__905)
                {
                    renderDebugNode__417(child__905, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5010, (S::Action<INode>) fn__4993);
            }
            else if (node__900 is Component)
            {
                t___2818 = (Component) node__900;
                out__901.Append("Component: ");
                t___5015 = t___2818.Name;
                out__901.Append(t___5015);
                out__901.Append("\n");
                t___5018 = t___2818.Attributes;
                void fn__4992(IAttribute attr__906)
                {
                    renderDebugAttr__419(attr__906, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5018, (S::Action<IAttribute>) fn__4992);
                t___5021 = t___2818.Children;
                void fn__4991(INode child__907)
                {
                    renderDebugNode__417(child__907, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5021, (S::Action<INode>) fn__4991);
                t___5024 = t___2818.Slots;
                void fn__4990(Slot slot__908)
                {
                    renderDebugNode__417(slot__908, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5024, (S::Action<Slot>) fn__4990);
            }
            else if (node__900 is Slot)
            {
                t___2819 = (Slot) node__900;
                out__901.Append("Slot: <:");
                t___5029 = t___2819.Name;
                out__901.Append(t___5029);
                out__901.Append(">\n");
                t___5032 = t___2819.Children;
                void fn__4989(INode child__909)
                {
                    renderDebugNode__417(child__909, out__901, indent__902 + "  ");
                }
                C::Listed.ForEach(t___5032, (S::Action<INode>) fn__4989);
            }
            else if (node__900 is Expression)
            {
                t___2820 = (Expression) node__900;
                out__901.Append("Expression: {");
                t___5037 = t___2820.Code;
                out__901.Append(t___5037);
                out__901.Append("}\n");
            }
            else if (node__900 is EEx)
            {
                t___2821 = (EEx) node__900;
                out__901.Append("EEx: ");
                t___5043 = t___2821.EexType.Kind;
                out__901.Append(t___5043);
                out__901.Append(" \u0022");
                t___5046 = t___2821.Code;
                out__901.Append(t___5046);
                out__901.Append("\u0022\n");
            }
            else if (node__900 is EExBlock)
            {
                t___2822 = (EExBlock) node__900;
                out__901.Append("EExBlock: ");
                t___5051 = t___2822.BlockType;
                out__901.Append(t___5051);
                out__901.Append(" ");
                t___5054 = t___2822.Expression;
                out__901.Append(t___5054);
                out__901.Append("\n");
                t___5057 = t___2822.Clauses;
                void fn__4988(EExClause clause__910)
                {
                    out__901.Append(indent__902 + "  Clause: ");
                    string t___4976 = clause__910.ClauseType;
                    out__901.Append(t___4976);
                    out__901.Append("\n");
                    G::IReadOnlyList<INode> t___4979 = clause__910.Children;
                    void fn__4974(INode child__911)
                    {
                        renderDebugNode__417(child__911, out__901, indent__902 + "    ");
                    }
                    C::Listed.ForEach(t___4979, (S::Action<INode>) fn__4974);
                }
                C::Listed.ForEach(t___5057, (S::Action<EExClause>) fn__4988);
            }
            else if (node__900 is Comment)
            {
                t___2823 = (Comment) node__900;
                out__901.Append("Comment: ");
                t___5062 = t___2823.Content;
                out__901.Append(t___5062);
                out__901.Append("\n");
            }
            else out__901.Append("Unknown node\n");
        }
        public static string RenderDebug(Document doc__896)
        {
            T::StringBuilder out__898 = new T::StringBuilder();
            out__898.Append("Document\n");
            G::IReadOnlyList<INode> t___4969 = doc__896.Children;
            void fn__4966(INode child__899)
            {
                renderDebugNode__417(child__899, out__898, "  ");
            }
            C::Listed.ForEach(t___4969, (S::Action<INode>) fn__4966);
            return out__898.ToString();
        }
        public static string RenderToDebug(Document doc__649)
        {
            return RenderDebug(doc__649);
        }
        internal static void jsonString__422(string s__941, T::StringBuilder out__942)
        {
            int t___4962;
            out__942.Append("\u0022");
            int idx__944 = 0;
            while (true)
            {
                if (!C::StringUtil.HasIndex(s__941, idx__944)) break;
                int c__945 = C::StringUtil.Get(s__941, idx__944);
                if (c__945 == RenderChars.Dquote) out__942.Append("\\\u0022");
                else if (c__945 == RenderChars.Backslash) out__942.Append("\\\\");
                else if (c__945 == RenderChars.Newline) out__942.Append("\\n");
                else if (c__945 == RenderChars.Cr) out__942.Append("\\r");
                else if (c__945 == RenderChars.Tab) out__942.Append("\\t");
                else
                {
                    try
                    {
                        C::StringUtil.AppendCodePoint(out__942, c__945);
                    }
                    catch
                    {
                    }
                }
                t___4962 = C::StringUtil.Next(s__941, idx__944);
                idx__944 = t___4962;
            }
            out__942.Append("\u0022");
        }
        internal static void renderJsonAttr__421(IAttribute attr__938, T::StringBuilder out__939)
        {
            string t___4923;
            string t___4926;
            string t___4931;
            string t___4935;
            string t___4941;
            string t___4946;
            string t___4950;
            StaticAttribute t___2733;
            DynamicAttribute t___2734;
            SpreadAttribute t___2735;
            SpecialAttribute t___2736;
            if (attr__938 is StaticAttribute)
            {
                t___2733 = (StaticAttribute) attr__938;
                out__939.Append("{\u0022type\u0022:\u0022static\u0022,\u0022name\u0022:");
                t___4923 = t___2733.Name;
                jsonString__422(t___4923, out__939);
                out__939.Append(",\u0022value\u0022:");
                t___4926 = t___2733.Value;
                jsonString__422(t___4926, out__939);
                out__939.Append("}");
            }
            else if (attr__938 is DynamicAttribute)
            {
                t___2734 = (DynamicAttribute) attr__938;
                out__939.Append("{\u0022type\u0022:\u0022dynamic\u0022,\u0022name\u0022:");
                t___4931 = t___2734.Name;
                jsonString__422(t___4931, out__939);
                out__939.Append(",\u0022expression\u0022:");
                t___4935 = t___2734.Expression.Code;
                jsonString__422(t___4935, out__939);
                out__939.Append("}");
            }
            else if (attr__938 is SpreadAttribute)
            {
                t___2735 = (SpreadAttribute) attr__938;
                out__939.Append("{\u0022type\u0022:\u0022spread\u0022,\u0022expression\u0022:");
                t___4941 = t___2735.Expression.Code;
                jsonString__422(t___4941, out__939);
                out__939.Append("}");
            }
            else if (attr__938 is SpecialAttribute)
            {
                t___2736 = (SpecialAttribute) attr__938;
                out__939.Append("{\u0022type\u0022:\u0022special\u0022,\u0022kind\u0022:");
                t___4946 = t___2736.Kind;
                jsonString__422(t___4946, out__939);
                out__939.Append(",\u0022expression\u0022:");
                t___4950 = t___2736.Expression.Code;
                jsonString__422(t___4950, out__939);
                out__939.Append("}");
            }
            else out__939.Append("null");
        }
        internal static void renderJsonNode__420(INode node__926, T::StringBuilder out__927)
        {
            string t___4855;
            string t___4860;
            G::IReadOnlyList<IAttribute> t___4863;
            G::IReadOnlyList<INode> t___4867;
            string t___4873;
            string t___4877;
            G::IReadOnlyList<IAttribute> t___4880;
            G::IReadOnlyList<INode> t___4884;
            G::IReadOnlyList<Slot> t___4888;
            string t___4894;
            G::IReadOnlyList<INode> t___4897;
            string t___4903;
            string t___4909;
            string t___4912;
            string t___4917;
            Text t___2696;
            Element t___2697;
            Component t___2698;
            Slot t___2699;
            Expression t___2700;
            EEx t___2701;
            Comment t___2702;
            if (node__926 is Text)
            {
                t___2696 = (Text) node__926;
                out__927.Append("{\u0022type\u0022:\u0022text\u0022,\u0022content\u0022:");
                t___4855 = t___2696.Content;
                jsonString__422(t___4855, out__927);
                out__927.Append("}");
            }
            else if (node__926 is Element)
            {
                t___2697 = (Element) node__926;
                out__927.Append("{\u0022type\u0022:\u0022element\u0022,\u0022tag\u0022:");
                t___4860 = t___2697.Tag;
                jsonString__422(t___4860, out__927);
                out__927.Append(",\u0022attributes\u0022:[");
                bool first__929 = true;
                t___4863 = t___2697.Attributes;
                void fn__4852(IAttribute attr__930)
                {
                    if (!first__929) out__927.Append(",");
                    first__929 = false;
                    renderJsonAttr__421(attr__930, out__927);
                }
                C::Listed.ForEach(t___4863, (S::Action<IAttribute>) fn__4852);
                out__927.Append("],\u0022children\u0022:[");
                first__929 = true;
                t___4867 = t___2697.Children;
                void fn__4851(INode child__931)
                {
                    if (!first__929) out__927.Append(",");
                    first__929 = false;
                    renderJsonNode__420(child__931, out__927);
                }
                C::Listed.ForEach(t___4867, (S::Action<INode>) fn__4851);
                out__927.Append("]}");
            }
            else if (node__926 is Component)
            {
                t___2698 = (Component) node__926;
                out__927.Append("{\u0022type\u0022:\u0022component\u0022,\u0022name\u0022:");
                t___4873 = t___2698.Name;
                jsonString__422(t___4873, out__927);
                out__927.Append(",\u0022componentType\u0022:\u0022");
                t___4877 = t___2698.ComponentType.Kind;
                out__927.Append(t___4877);
                out__927.Append("\u0022,\u0022attributes\u0022:[");
                bool first__932 = true;
                t___4880 = t___2698.Attributes;
                void fn__4850(IAttribute attr__933)
                {
                    if (!first__932) out__927.Append(",");
                    first__932 = false;
                    renderJsonAttr__421(attr__933, out__927);
                }
                C::Listed.ForEach(t___4880, (S::Action<IAttribute>) fn__4850);
                out__927.Append("],\u0022children\u0022:[");
                first__932 = true;
                t___4884 = t___2698.Children;
                void fn__4849(INode child__934)
                {
                    if (!first__932) out__927.Append(",");
                    first__932 = false;
                    renderJsonNode__420(child__934, out__927);
                }
                C::Listed.ForEach(t___4884, (S::Action<INode>) fn__4849);
                out__927.Append("],\u0022slots\u0022:[");
                first__932 = true;
                t___4888 = t___2698.Slots;
                void fn__4848(Slot slot__935)
                {
                    if (!first__932) out__927.Append(",");
                    first__932 = false;
                    renderJsonNode__420(slot__935, out__927);
                }
                C::Listed.ForEach(t___4888, (S::Action<Slot>) fn__4848);
                out__927.Append("]}");
            }
            else if (node__926 is Slot)
            {
                t___2699 = (Slot) node__926;
                out__927.Append("{\u0022type\u0022:\u0022slot\u0022,\u0022name\u0022:");
                t___4894 = t___2699.Name;
                jsonString__422(t___4894, out__927);
                out__927.Append(",\u0022children\u0022:[");
                bool first__936 = true;
                t___4897 = t___2699.Children;
                void fn__4847(INode child__937)
                {
                    if (!first__936) out__927.Append(",");
                    first__936 = false;
                    renderJsonNode__420(child__937, out__927);
                }
                C::Listed.ForEach(t___4897, (S::Action<INode>) fn__4847);
                out__927.Append("]}");
            }
            else if (node__926 is Expression)
            {
                t___2700 = (Expression) node__926;
                out__927.Append("{\u0022type\u0022:\u0022expression\u0022,\u0022code\u0022:");
                t___4903 = t___2700.Code;
                jsonString__422(t___4903, out__927);
                out__927.Append("}");
            }
            else if (node__926 is EEx)
            {
                t___2701 = (EEx) node__926;
                out__927.Append("{\u0022type\u0022:\u0022eex\u0022,\u0022eexType\u0022:\u0022");
                t___4909 = t___2701.EexType.Kind;
                out__927.Append(t___4909);
                out__927.Append("\u0022,\u0022code\u0022:");
                t___4912 = t___2701.Code;
                jsonString__422(t___4912, out__927);
                out__927.Append("}");
            }
            else if (node__926 is Comment)
            {
                t___2702 = (Comment) node__926;
                out__927.Append("{\u0022type\u0022:\u0022comment\u0022,\u0022content\u0022:");
                t___4917 = t___2702.Content;
                jsonString__422(t___4917, out__927);
                out__927.Append("}");
            }
            else out__927.Append("null");
        }
        public static string RenderJson(Document doc__921)
        {
            T::StringBuilder out__923 = new T::StringBuilder();
            out__923.Append("{\u0022type\u0022:\u0022document\u0022,\u0022children\u0022:[");
            bool first__924 = true;
            G::IReadOnlyList<INode> t___4830 = doc__921.Children;
            void fn__4827(INode child__925)
            {
                if (!first__924) out__923.Append(",");
                first__924 = false;
                renderJsonNode__420(child__925, out__923);
            }
            C::Listed.ForEach(t___4830, (S::Action<INode>) fn__4827);
            out__923.Append("]}");
            return out__923.ToString();
        }
        public static string RenderToJson(Document doc__651)
        {
            return RenderJson(doc__651);
        }
        public static string ParseAndRender(string input__653)
        {
            Document doc__655;
            doc__655 = Parse(input__653);
            return RenderHtml(doc__655);
        }
        public static bool ParseAndValidate(string input__656)
        {
            Parse(input__656);
            return true;
        }
        public static string Version;
        public static string Name;
        public static bool IsUpper(int c__1017)
        {
            bool return__346;
            if (c__1017 >= Chars.UpperA)
            {
                return__346 = c__1017 <= Chars.UpperZ;
            }
            else
            {
                return__346 = false;
            }
            return return__346;
        }
        static HeexGlobal()
        {
            VoidElements = C::Listed.CreateReadOnlyList<string>("area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr");
            Version = "0.1.0";
            Name = "heex";
        }
    }
}

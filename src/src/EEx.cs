namespace Heex
{
    public class EEx: INode
    {
        readonly EExType eexType__583;
        readonly string code__584;
        readonly Span ? span__585;
        public string NodeType()
        {
            return "eex";
        }
        public string ToString()
        {
            string return__245;
            if (this.eexType__583.Kind == "output")
            {
                return__245 = "<%= " + this.code__584 + " %>";
            }
            else if (this.eexType__583.Kind == "comment")
            {
                return__245 = "<%# " + this.code__584 + " %>";
            }
            else
            {
                return__245 = "<% " + this.code__584 + " %>";
            }
            return return__245;
        }
        public EEx(EExType eexType__591, string code__592, Span ? span__593)
        {
            this.eexType__583 = eexType__591;
            this.code__584 = code__592;
            this.span__585 = span__593;
        }
        public EExType EexType
        {
            get
            {
                return this.eexType__583;
            }
        }
        public string Code
        {
            get
            {
                return this.code__584;
            }
        }
        public Span ? Span
        {
            get
            {
                return this.span__585;
            }
        }
    }
}

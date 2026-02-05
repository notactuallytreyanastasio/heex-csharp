namespace Heex
{
    public class EExType
    {
        public static readonly EExType Output = new EExType("output");
        public static readonly EExType Exec = new EExType("exec");
        public static readonly EExType Comment = new EExType("comment");
        string kind__579;
        public EExType(string k__581)
        {
            this.kind__579 = k__581;
        }
        public string Kind
        {
            get
            {
                return this.kind__579;
            }
            set
            {
                this.kind__579 = value;
            }
        }
    }
}

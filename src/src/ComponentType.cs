namespace Heex
{
    public class ComponentType
    {
        public static readonly ComponentType Local = new ComponentType("local");
        public static readonly ComponentType Remote = new ComponentType("remote");
        string kind__540;
        public ComponentType(string k__542)
        {
            this.kind__540 = k__542;
        }
        public string Kind
        {
            get
            {
                return this.kind__540;
            }
            set
            {
                this.kind__540 = value;
            }
        }
    }
}

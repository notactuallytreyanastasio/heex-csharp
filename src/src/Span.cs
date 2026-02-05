namespace Heex
{
    public class Span
    {
        readonly Location start__453;
        readonly Location end__454;
        public string ToString()
        {
            return this.start__453.ToString() + "-" + this.end__454.ToString();
        }
        public Span(Location start__458, Location end__459)
        {
            this.start__453 = start__458;
            this.end__454 = end__459;
        }
        public Location Start
        {
            get
            {
                return this.start__453;
            }
        }
        public Location End
        {
            get
            {
                return this.end__454;
            }
        }
    }
}

using S = System;
namespace Heex
{
    public class Location
    {
        readonly int line__444;
        readonly int column__445;
        readonly int offset__446;
        public string ToString()
        {
            return S::Convert.ToString(this.line__444) + ":" + S::Convert.ToString(this.column__445);
        }
        public Location(int line__450, int column__451, int offset__452)
        {
            this.line__444 = line__450;
            this.column__445 = column__451;
            this.offset__446 = offset__452;
        }
        public int Line
        {
            get
            {
                return this.line__444;
            }
        }
        public int Column
        {
            get
            {
                return this.column__445;
            }
        }
        public int Offset
        {
            get
            {
                return this.offset__446;
            }
        }
    }
}

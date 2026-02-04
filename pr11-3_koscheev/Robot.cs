using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11_3_koscheev
{
    class Robot
    {
        private int kollife;
        
        public int Kollife
        {
            get { return kollife; }
            set
            {
                if (value > 0) kollife = value;
                else kollife = 0;
            }
        }
        public int DecreaseLife()
        {
            Random rnd = new Random();
            int fecreasePercent = rnd.Next(10, 51);
            int oldLife = kollife;
            kollife = kollife - (kollife * fecreasePercent / 100);
            return fecreasePercent;
        }
        public void InOtherRobotsLife(int amount)
        {
            Kollife += amount;
        }
    }
}

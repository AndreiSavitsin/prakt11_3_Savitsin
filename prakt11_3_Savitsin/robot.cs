using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt11_3_Savitsin
{
    class robot
    {
        public int kollife;

        public int getlife()
        {
            return kollife;
        }

        public void min(int a)
        {
            kollife = a;
            kollife = (int)kollife / 2;
        }

        public void kol(int start, robot[] mod)
        {
            if (start <= 0) return;

            double diff = start - this.kollife;
            double proc = (diff / (double)start) * 100;

            if (proc >= 50)
            {
                foreach (var a in mod) a.kollife += 30;
            }
            else if (proc >= 30)
            {
                foreach (var a in mod) a.kollife += 20;
            }
        }
    } 
}

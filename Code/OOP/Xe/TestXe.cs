using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Xe
{
    internal class TestXe
    {
        public static void Run()
        {
            Xe[] dsXe = new Xe[3];

            dsXe[0] = new XeToyota();
            dsXe[1] = new XeHonda();
            dsXe[2] = new XeBMW();

            foreach (Xe xe in dsXe)
            {
                xe.Who();
            }
        }
    }
}

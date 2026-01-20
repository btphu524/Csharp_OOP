using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Xe
{
    internal class XeHonda : Xe
    {
        public XeHonda() : base("Toi la Honda") { }
        public override void Who()
        {
            Console.WriteLine(myName);
        }
    }
}

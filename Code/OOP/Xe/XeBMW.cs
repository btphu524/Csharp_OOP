using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Xe
{
    internal class XeBMW : Xe
    {
        public XeBMW() : base("Toi la BMW") { }
        public override void Who()
        {
            Console.WriteLine(myName);
        }
    }
}

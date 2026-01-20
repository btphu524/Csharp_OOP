using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Xe
{
    internal class XeToyota : Xe
    {
        public XeToyota() : base("Toi la Toyota") { }

        public override void Who()
        {
            Console.WriteLine(myName);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code.OOP.Xe
{
    internal class Xe
    {
        protected string myName;

        public Xe(string name)
        {
            myName = name;
        }

        public virtual void Who()
        {
            Console.WriteLine(myName);
        }
    }
}

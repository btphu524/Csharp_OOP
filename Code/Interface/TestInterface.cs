using System;

namespace Code.Interface
{
    internal class TestInterface
    {
        public static void Run()
        {
            IDisplay d1 = new Dog("Lu Lu");
            IDisplay d2 = new Cat("Mun");

            Console.WriteLine("Dog name: " + d1.Name);
        }
    }

}

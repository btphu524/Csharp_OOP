using System;

namespace Code.Interface
{
    public class Cat : IDisplay
    {
        public string Name { get; set; }

        public Cat(string name)
        {
            Name = name;
        }
    }
}
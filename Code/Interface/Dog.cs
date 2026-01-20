using System;

namespace Code.Interface
{
    public class Dog : IDisplay
    {
        public string Name { get; set; }

        public Dog(string name)
        {  
            Name = name; 
        }
    }
}
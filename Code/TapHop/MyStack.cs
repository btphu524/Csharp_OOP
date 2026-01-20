using System;
using System.Collections;

namespace Code.TapHop
{
    internal class MyStack
    {
        public static void Run()
        {
            Stack myStack = new Stack();
            Random rd = new Random();

            for (int i = 0; i < 5; i++)
            {
                myStack.Push(rd.Next(1, 100));
            }

            Console.WriteLine("Stack ban dau:");
            PrintStack(myStack);

            Console.WriteLine("\n1. Lay mot gia tri ra:");
            object x1 = myStack.Pop();
            Console.WriteLine("Gia tri lay ra: " + x1);
            PrintStack(myStack);

            Console.WriteLine("\n2. Lay tiep mot gia tri nua:");
            object x2 = myStack.Pop();
            Console.WriteLine("Gia tri lay ra: " + x2);
            PrintStack(myStack);

            Console.WriteLine("\n3. Xem gia tri o dinh stack:");
            object x3 = myStack.Peek();
            Console.WriteLine("Gia tri o dinh: " + x3);
            PrintStack(myStack);

            Console.WriteLine("\n4. Dua vao stack mot gia tri:");
            int newValue = rd.Next(1, 100);
            myStack.Push(newValue);
            Console.WriteLine("Gia tri dua vao: " + newValue);
            PrintStack(myStack);
        }

        private static void PrintStack(Stack s)
        {
            Console.Write("Stack (dinh -> day): ");
            foreach (var item in s)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }
}
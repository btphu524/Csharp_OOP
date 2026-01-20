using System;
using System.Collections;

namespace Code.TapHop
{
    internal class MyQueue
    {
        public static void Run()
        {
            Queue myQueue = new Queue();
            Random rd = new Random();

            for (int i = 0; i < 5; i++)
            {
                myQueue.Enqueue(rd.Next(1, 100));
            }

            Console.WriteLine("Queue ban dau:");
            PrintQueue(myQueue);

            Console.WriteLine("\n1. Lay mot gia tri ra:");
            object x1 = myQueue.Dequeue();
            Console.WriteLine("Gia tri lay ra: " + x1);
            PrintQueue(myQueue);

            Console.WriteLine("\n2. Lay tiep mot gia tri nua:");
            object x2 = myQueue.Dequeue();
            Console.WriteLine("Gia tri lay ra: " + x2);
            PrintQueue(myQueue);

            Console.WriteLine("\n3. Xem gia tri o dau queue:");
            object x3 = myQueue.Peek();
            Console.WriteLine("Gia tri o dau: " + x3);
            PrintQueue(myQueue);

            Console.WriteLine("\n4. Dua vao queue mot gia tri:");
            int newValue = rd.Next(1, 100);
            myQueue.Enqueue(newValue);
            Console.WriteLine("Gia tri dua vao: " + newValue);
            PrintQueue(myQueue);
        }

        private static void PrintQueue(Queue queue)
        {
            Console.Write("Cac phan tu trong queue: ");
            foreach (var item in queue)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }
}
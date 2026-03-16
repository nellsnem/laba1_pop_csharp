using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace laba1_pop
{
    internal class Program
    {
        private int step = 2;
        private bool[] canStop;
        private int threadCount = 9;
        private int[] time = { 4000, 9000, 8000, 2000, 7000, 6000, 5000, 1000, 3000 };

        static void Main(string[] args)
        {
            (new Program()).Start();
            Console.ReadKey();
        }


        void Start()
        {
            canStop = new bool[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int id = i;
                Thread t = new Thread(() => Calculator(id));
                t.Start();
            }

            Thread stoperThread = new Thread(Stoper);
            stoperThread.Start();
        }

        void Calculator(int id)
        {
            long sum = 0;
            long value = 0;
            long count = 0;

            while (!Volatile.Read(ref canStop[id]))
            {
                sum += value;
                value += step;
                count++;
            }
            Console.WriteLine($"Thread {id + 1}");
            Console.WriteLine($"Sum = {sum}");
            Console.WriteLine($"Elements = {count}");
            Console.WriteLine();
        }

        void Stoper()
        {
            int[] sortedTime = new int[threadCount];
            int[] sortedId = new int[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                sortedTime[i] = time[i];
                sortedId[i] = i;
            }

            for (int i = 0; i < threadCount - 1; i++)
            {
                for (int j = 0; j < threadCount - 1 - i; j++)
                {
                    if (sortedTime[j] > sortedTime[j + 1])
                    {
                        int tempTime = sortedTime[j];
                        sortedTime[j] = sortedTime[j + 1];
                        sortedTime[j + 1] = tempTime;

                        int tempId = sortedId[j];
                        sortedId[j] = sortedId[j + 1];
                        sortedId[j + 1] = tempId;
                    }
                }
            }

            int allTime = 0;
            for (int i = 0; i < threadCount; i++)
            {
                Thread.Sleep(sortedTime[i] - allTime);
                allTime = sortedTime[i];
                Volatile.Write(ref canStop[sortedId[i]], true);
            }
        }
    }
}

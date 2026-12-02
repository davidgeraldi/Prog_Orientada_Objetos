using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            A[] vet = new A[10];

            for(int i = 0; i < 10; i++)
            {
                vet[i] = new A();
            }


            for (int i=0; i < 10; i++)
            {
                Console.WriteLine($"{vet[i].c} : {vet[i].s} ");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista1Ex2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int area;
            Console.WriteLine("Digite o comprimento de uma aresta do quadrado: ");
            a = int.Parse(Console.ReadLine());
            area = a * a;
            Console.WriteLine("A área do quadrado é {0}", area);
            Console.ReadLine();
        }
    }
}

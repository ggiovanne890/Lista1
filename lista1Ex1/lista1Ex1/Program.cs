using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista1Ex1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int b;
            int h;
            int a;

            Console.WriteLine("Digite a largura do retângulo: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a altura do retângulo: ");
            h = int.Parse(Console.ReadLine());
            a = b * h;
            Console.WriteLine("A área do retangulo é {0}", a);
            Console.ReadLine();

        }
    }
}

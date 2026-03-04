using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12
{
    internal class Program
    {
        static void Main(string[] args)
        {

          Dictionary < int ,string> productos = new Dictionary< int ,string>();

            productos.Add(2020," lapiz");
            productos.Add(9526, "borrador");
            productos.Add(2026, " aacuarelas");
            productos.Add(1898, " temperas");
            productos.Add(1587, " celofan");

            foreach (var item in productos)
            {
                Console.WriteLine(item.Key + item.Value);
            }


        }
    }
}

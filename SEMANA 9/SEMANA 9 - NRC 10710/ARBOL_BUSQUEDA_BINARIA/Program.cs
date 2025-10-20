using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOL_BUSQUEDA_BINARIA
{
    class Program
    {
        public static ArbolBB abb = new ArbolBB();
        static void Main(string[] args)
        {
            int op;
            do
            {
                Console.WriteLine("Ejemplito de edades con ABB");
                Console.WriteLine("1. Insertar edad");
                Console.WriteLine("2. Listar edades - PreOrden");
                Console.WriteLine("3. Buscar edad");
                Console.WriteLine("4. Eliminar edad");
                Console.WriteLine("5. Salir");
                Console.Write("Digite # de opción: ");
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:abb.Insertar();break;
                    case 2:abb.PreOrden(); break;
                    case 3:abb.Buscar(); break;
                    case 4:abb.Eliminar(); break;
                    case 5:Console.WriteLine("Saliste"); break;
                    default:Console.WriteLine("Digite opción correcta");  break;
                }
            } while (op!=5);
            Console.ReadKey();
        }
    }
}

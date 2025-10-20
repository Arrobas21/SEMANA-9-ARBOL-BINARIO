using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ÁRBOL_BÚSQUEDA_BINARIA
{
    class Program
    {
        public static ARBOL_BB abb = new ARBOL_BB();
        static void Main(string[] args)
        {
            int op;
            do
            {
                Console.WriteLine("Caso de estaturas: ");
                Console.WriteLine("1. Agregar estatura");
                Console.WriteLine("2. Listar estaturas - PostOrden");
                Console.WriteLine("3. Buscar estatura");
                Console.WriteLine("4. Eliminar estatura");
                Console.WriteLine("5. Salir");
                Console.Write("Digite # de opción: ");
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:abb.Agregar_Estatura(); break;
                    case 2: abb.ListadoPostOrden(); break;
                    case 3: abb.Buscar(); break;
                    case 4:abb.Eliminar(); break;
                    case 5: Console.WriteLine("Saliste del sw"); break;
                    default:Console.WriteLine("Digite # opción correcta");break;
                }
            } while (op!=5);
            Console.ReadKey();
        }
    }
}

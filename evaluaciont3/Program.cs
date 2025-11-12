using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using bibliotecarreglo;

namespace evaluaciont3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de números del arreglo: ");
            int n = int.Parse(Console.ReadLine());

            Arreglo arreglo = new Arreglo(n);
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==== MENÚ PRINCIPAL ====");
                Console.WriteLine("[1] Mostrar elementos");
                Console.WriteLine("[2] Elevar a una potencia");
                Console.WriteLine("[3] Modificar valor en posición");
                Console.WriteLine("[4] Mostrar en orden descendente");
                Console.WriteLine("[0] Salir");
                Console.Write("\nSeleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        arreglo.Mostrar();
                        break;

                    case 2:
                        Console.Write("Ingrese la potencia: ");
                        int p = int.Parse(Console.ReadLine());
                        arreglo.MostrarPotencia(p);
                        break;

                    case 3:
                        Console.Write("Ingrese la posición (índice desde 0): ");
                        int pos = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese el nuevo valor: ");
                        int val = int.Parse(Console.ReadLine());
                        arreglo.ModificarValor(pos, val);
                        break;

                    case 4:
                        arreglo.MostrarOrdenDescendente();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }
    }
}

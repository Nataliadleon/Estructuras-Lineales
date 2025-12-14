using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras_Lineales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EstructurasLineales estructuras = new EstructurasLineales();

            // ======================
            // PILA
            Stack<int> pila = estructuras.CrearPila();
            Console.WriteLine("=== PILA DINÁMICA ===");
            Console.Write("Elementos: ");
            foreach (int item in estructuras.MostrarPila(pila))
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Elemento eliminado: " + estructuras.EliminarPila(pila));
            Console.WriteLine("Elemento superior: " + estructuras.VerPila(pila));
            Console.WriteLine();

            // ======================
            // COLA
            Queue<int> cola = estructuras.CrearCola();
            Console.WriteLine("=== COLA DINÁMICA ===");
            Console.Write("Elementos: ");
            foreach (int item in estructuras.MostrarCola(cola))
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Elemento eliminado: " + estructuras.EliminarCola(cola));
            Console.WriteLine("Elemento al frente: " + estructuras.VerCola(cola));
            Console.WriteLine();

            // ======================
            // LISTA ENLAZADA
            LinkedList<int> lista = estructuras.CrearLista();
            Console.WriteLine("=== LISTA ENLAZADA DINÁMICA ===");
            Console.Write("Elementos: ");
            foreach (int item in lista)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }

   
}


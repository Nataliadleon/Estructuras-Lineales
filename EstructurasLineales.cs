using System.Collections.Generic;

namespace Estructuras_Lineales
{
    
internal class EstructurasLineales
    {
        // ======================
        // PILA DINÁMICA
        public Stack<int> CrearPila()
        {
            Stack<int> pila = new Stack<int>();
            pila.Push(10);
            pila.Push(20);
            pila.Push(30);
            return pila;
        }

        public int EliminarPila(Stack<int> pila)
        {
            return pila.Pop();
        }

        public int VerPila(Stack<int> pila)
        {
            return pila.Peek();
        }

        public IEnumerable<int> MostrarPila(Stack<int> pila)
        {
            return pila;
        }

        // ======================
        // COLA DINÁMICA
        public Queue<int> CrearCola()
        {
            Queue<int> cola = new Queue<int>();
            cola.Enqueue(100);
            cola.Enqueue(200);
            cola.Enqueue(300);
            return cola;
        }

        public int EliminarCola(Queue<int> cola)
        {
            return cola.Dequeue();
        }

        public int VerCola(Queue<int> cola)
        {
            return cola.Peek();
        }

        public IEnumerable<int> MostrarCola(Queue<int> cola)
        {
            return cola;
        }

        // ======================
        // LISTA ENLAZADA DINÁMICA
        public LinkedList<int> CrearLista()
        {
            LinkedList<int> lista = new LinkedList<int>();
            lista.AddLast(1);
            lista.AddLast(2);
            lista.AddLast(3);
            lista.AddFirst(0);
            return lista;
        }
    }

}

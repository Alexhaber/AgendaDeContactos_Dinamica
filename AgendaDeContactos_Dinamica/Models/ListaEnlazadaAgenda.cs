using System.Timers;

namespace AgendaDeContactos_Dinamica.Models
{
    //clase que representa una lista enlazada generica
    public class ListaEnlazadaAgenda<T>
    {
        public Nodo<T>? First { get; private set; }

        public Nodo<T>? Last { get; private set; }

        public int Count { get; private set; }

        //El primer y ultimo nodo son nulos al iniciar la lista
        public ListaEnlazadaAgenda()
        {
            First = null;
            Last = null;
        }

        //agrega un nodo al final de la lista
        public void AddLast(Nodo<T> newNodo)
        {
            if (First == null)
            {
                First = newNodo;
                Last = newNodo;
            }
            else
            {
                Last.Next = newNodo;
                Last = newNodo;
            }
            Count++;
        }

        //remueve un nodo especifico de la lista
        public void Remove(Nodo<T> nodo)
        {

            if (First == null || Count == 0)
            {
                Console.WriteLine("No hay contactos al que remover en la lista");
                return;
            }

            if (First == nodo)
            {
                if (Count > 1)
                {
                    First = First.Next;
                }
                else
                {
                    First = null;
                    Last = null;
                }
                Count--;
                return;
            }

            Nodo<T> previous = First;
            Nodo<T> current = previous.Next;

            while (current != null && current != nodo)
            {
                previous = current;
                current = previous.Next;
            }

            if (current != null)
            {
                previous.Next = current.Next;
                Count--;
            }
        }
    }
}

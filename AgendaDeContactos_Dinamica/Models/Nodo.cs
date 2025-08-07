namespace AgendaDeContactos_Dinamica.Models
{
    //representa un nodo de la lista enlazada ListaEnlazadaAgenda<T>
    public class Nodo<T>
    {
        public T Data { get; set; }
        public Nodo<T>? Next { get; set; }

        public Nodo(T data)
        {
            Data = data;
            Next = null;
        }
    }
}

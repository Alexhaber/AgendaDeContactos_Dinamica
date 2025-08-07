using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgendaDeContactos_Dinamica.Models;

namespace AgendaDeContactos_Dinamica.Services
{
    public class AgendaService
    {
        //intancia de la lista generica inicializada con Contacto
        ListaEnlazadaAgenda<Contacto> listaContactos = new ListaEnlazadaAgenda<Contacto>();

        //Al ListaEnlazadaAgenda generica este metodo utiliza una instancia que toma a la Clase contacto
        //como T para poder acceder a los campos de Data, cosa que no se puede directamente en Lista generica
        
        public Nodo<Contacto> FindByNombre()
        {
            Console.WriteLine("Ingrese el nombre del contacto a buscar:");
            string input = Console.ReadLine();

            Nodo<Contacto> nodoActual = listaContactos.First;

            //realiza una busqueda secuencial
            while (nodoActual != null && !nodoActual.Data.Nombre.Equals(input))
            {
                nodoActual = nodoActual.Next;
            }

            return nodoActual;
        }

        //toma los input del usuario y otorga valor a los datos de un objeto de tipo Contacto
        //crea un nodo con el objeto y lo envía como parametro a .AddLast()
        public void crearNodo()
        {
            Contacto Con = new Contacto();
            
            Console.WriteLine("Ingrese el nombre del contacto:");
            Con.Nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el teléfono del contacto:");
            Con.Telefono = Console.ReadLine();
            Console.WriteLine("Ingrese el email del contacto:");
            Con.Email = Console.ReadLine();

            Nodo<Contacto> nodo = new Nodo<Contacto>(Con);

            listaContactos.AddLast(nodo);
        }

        //ejecuta .FindByNombre y si el retorno no es nulo lo elimina de listacon con .Remove()
        public void BorrarByNombre( )
        {
            var result = FindByNombre();

            if (result != null)
            {
                listaContactos.Remove(result);
                Console.WriteLine("Contacto eliminado");
            }
            else
            {
                Console.WriteLine("No se encontró el contacto");
            }
        }

        // recorre listaCon y muestra sus elementos
        public void MostrarContactos()
        {
            Console.WriteLine($"Lista de Contactos: {listaContactos.Count} Contactos");
            if (listaContactos.First == null)
            {
                Console.WriteLine("No hay contactos en la lista");
                return;
            }

            Console.WriteLine($"{listaContactos.First.Data.Nombre}");
            Nodo<Contacto>? nodoActual = listaContactos.First.Next;

            try
            {
                while (nodoActual != null)
                {
                    Console.WriteLine(nodoActual.Data.Nombre);
                    nodoActual = nodoActual.Next;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al mostrar los contactos: " + ex.Message);
            }
        }
    }
}

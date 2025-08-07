using AgendaDeContactos_Dinamica.Services;

class Program
{
    static void Main(string[] args)
    {
        //ListaEnlazadaAgenda<Contacto> agenda = new();
        AgendaService agService = new AgendaService();
        string? input = "";
        bool loop = true;

        do
        {
            Console.WriteLine("Agenda de Contactos Dinámica " +
                "\n1.Agregar contacto al final \n2.Eliminar contacto por nombre \n3.Lista de contactos \n4.Salir");

            input = Console.ReadLine();
            Console.WriteLine("");
            switch (input)
            {
                case "1":
                    agService.crearNodo();
                    break;

                case "2":
                    agService.BorrarByNombre();
                    break;

                case "3":
                    agService.MostrarContactos();
                    break;

                case "4":
                    loop = false;
                    Console.WriteLine("Saliendo");
                    break;

                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }

            if (!loop)
            {
                break;
            }
            else if (input != "4")
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar");
                Console.ReadKey();
                Console.Clear();
            }

        } while (loop);
        
    }
}

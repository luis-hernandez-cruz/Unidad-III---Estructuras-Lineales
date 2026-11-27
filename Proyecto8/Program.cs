namespace Proyecto8_Banco
{
    internal class Program
    {
        static void Main()
        {
            int opcion;
            ColaPrioridad cola = new ColaPrioridad();

            do
            {
                Console.Clear();
                Console.WriteLine("=== BANCO ===");
                Console.WriteLine("1. Generar turno.");
                Console.WriteLine("2. Atender cliente.");
                Console.WriteLine("3. Mostrar clientes en espera.");
                Console.WriteLine("0. Salir");

                Console.Write("\nOpcion: ");
                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 4)
                {
                    Console.WriteLine("Ingrese una opción válida");
                }

                switch (opcion)
                {
                    case 1: // Generar turno

                        int turno;
                        string nombre;
                        int prioridad;

                        Console.Clear();
                        Console.Write("Turno: ");
                        while (!int.TryParse(Console.ReadLine(), out turno) || turno < 1)
                        {
                            Console.WriteLine("Ingrese un número positivo mayor a 0.");
                        }

                        Console.Write("Nombre: ");
                        nombre = Console.ReadLine();

                        Console.Write("Prioridad: ");
                        while(!int.TryParse(Console.ReadLine(),out prioridad) || prioridad < 0)
                        {
                            Console.WriteLine("Ingrese una opción válida.");
                        }

                        Cliente cliente = new Cliente(turno, nombre, prioridad);

                        cola.Insertar(cliente);
                        break;


                    case 2: // Atender

                        Console.Clear();
                        cola.Atender();
                        Console.WriteLine("Cliente atendido.");
                        Console.ReadKey();

                        break;

                    case 3:

                        Console.Clear();
                        cola.Mostrar();
                        Console.ReadKey();

                        break;
                }
            }
            while (opcion != 0);
        }
    }
}
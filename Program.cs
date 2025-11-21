using System;
using System.Collections.Generic;

namespace PilasYColas
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("        MENÚ PRINCIPAL – TAREA       ");
                Console.WriteLine("=====================================");
                Console.WriteLine("1. Historial de Navegación (Pila)");
                Console.WriteLine("2. Atención al Cliente en Banco (Cola)");
                Console.WriteLine("3. Salir");
                Console.WriteLine("=====================================");
                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Intenta nuevamente.");
                    Console.ReadLine();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        HistorialNavegacion(); // Aquí llamo el ejercicio de pilas
                        break;

                    case 2:
                        AtencionBanco(); // Aquí el ejercicio de colas
                        break;

                    case 3:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 3)
                {
                    Console.WriteLine("\nPresiona ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 3);
        }

        // ======================================================
        //   PARTE I – PILAS (STACKS)
        //   Aquí manejo el historial como lo haría un navegador
        // ======================================================
        static void HistorialNavegacion()
        {
            Stack<string> historial = new Stack<string>(); // Pila donde guardo las páginas
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== HISTORIAL DE NAVEGACIÓN (PILA) =====");
                Console.WriteLine("1. Visitar nueva página");
                Console.WriteLine("2. Regresar a la página anterior");
                Console.WriteLine("3. Mostrar historial");
                Console.WriteLine("4. Volver al menú principal");
                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida.");
                    Console.ReadLine();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa la URL de la nueva página: ");
                        string pagina = Console.ReadLine();
                        historial.Push(pagina); // Aquí agrego la página a la pila
                        Console.WriteLine("Página añadida al historial.");
                        break;

                    case 2:
                        // Aquí simplemente saco la página actual y muestro la anterior
                        if (historial.Count > 1)
                        {
                            historial.Pop();
                            Console.WriteLine("Regresaste a: " + historial.Peek());
                        }
                        else
                        {
                            Console.WriteLine("No puedes regresar más.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- Historial actual ---");
                        if (historial.Count == 0)
                        {
                            Console.WriteLine("El historial está vacío.");
                        }
                        else
                        {
                            // Aquí muestro todas las páginas guardadas
                            foreach (var url in historial)
                                Console.WriteLine("- " + url);
                        }
                        break;

                    case 4:
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresiona ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 4);
        }

        // ======================================================
        //   PARTE II – COLAS (QUEUES)
        //   Aquí simulo cómo atienden clientes en un banco
        // ======================================================
        static void AtencionBanco()
        {
            Queue<string> cola = new Queue<string>(); // Cola de espera
            string clienteActual = null; // Cliente que está siendo atendido ahora
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== ATENCIÓN AL CLIENTE (COLA) =====");
                Console.WriteLine("1. Agregar cliente a la cola");
                Console.WriteLine("2. Atender cliente");
                Console.WriteLine("3. Ver clientes en espera");
                Console.WriteLine("4. Cliente siendo atendido");
                Console.WriteLine("5. Volver al menú principal");
                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida.");
                    Console.ReadLine();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del cliente: ");
                        string cliente = Console.ReadLine();
                        cola.Enqueue(cliente); // Aquí lo agrego al final de la cola
                        Console.WriteLine("Cliente agregado.");
                        break;

                    case 2:
                        // Aquí paso al siguiente cliente y lo guardo
                        if (cola.Count > 0)
                        {
                            clienteActual = cola.Dequeue();
                            Console.WriteLine("Atendiendo a: " + clienteActual);
                        }
                        else
                        {
                            clienteActual = null;
                            Console.WriteLine("No hay clientes en espera.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- Clientes en espera ---");
                        if (cola.Count == 0)
                        {
                            Console.WriteLine("No hay clientes.");
                        }
                        else
                        {
                            // Aquí muestro todos los clientes esperando
                            foreach (var c in cola)
                                Console.WriteLine("- " + c);
                        }
                        break;

                    case 4:
                        // Aquí muestro quién está en ventanilla ahora mismo
                        if (clienteActual != null)
                        {
                            Console.WriteLine("Cliente siendo atendido: " + clienteActual);
                        }
                        else
                        {
                            Console.WriteLine("No se está atendiendo a nadie.");
                        }
                        break;

                    case 5:
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresiona ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 5);
        }
    }
}

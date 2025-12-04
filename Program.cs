using System;
using System.Threading;
namespace CafeteriaUniversitaria
{
    class Program
    {
        // Matriz 2D: [0=Mañana, 1=Tarde] x [20 reservas]
        static string[,] reservas = new string[2, 20];
        static string[] combos = { "Café + Pan", "Jugo + Sándwich", "Café + Galletas" };
        static double[] precios = { 5.50, 8.00, 6.50 };
        static string[] nombresTurno = { "Mañana", "Tarde" };
        static void Main(string[] args)
        {
            Console.Title = " Sistema de Reservas - Cafetería UPN";
            InicializarReservas();
            CargarDatosEjemplo(); // Datos precargados (incluye a Yajaira Cabellos)
            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();
                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    continuar = ProcesarOpcion(opcion);
                }
                else
                {
                    Console.WriteLine("❌ Opción inválida. Intente de nuevo.");
                }
            }
            // Mensaje de Despedida (Easter Egg simplificado)
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\n\t¡Gracias por usar el Sistema de Reservas!");
            MensajeDespedida();
            Console.ResetColor();
            Thread.Sleep(2000);
        }
        // Inicializa todas las reservas como "DISPONIBLE"
        static void InicializarReservas()
        {
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 20; j++)
                    reservas[i, j] = "DISPONIBLE";
        }
        // Carga datos de ejemplo, incluyendo reservas para Yajaira Cabellos
        static void CargarDatosEjemplo()
        {
            reservas[0, 0] = "Yajaira Cabellos|Café + Pan";
            reservas[0, 1] = "Carlos Mendoza|Jugo + Sándwich";
            reservas[0, 2] = "Yajaira Cabellos|Café + Galletas";
            reservas[1, 0] = "Yajaira Cabellos|Jugo + Sándwich";
            reservas[1, 3] = "Ana López|Café + Galletas";
        }
        // Muestra el menú principal
        static void MostrarMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═════════════════════════════════════╗");
            Console.WriteLine("║       CAFETERÍA UPN - RESERVAS    ║");
            Console.WriteLine("╚═════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\n1. Ver menú de combos");
            Console.WriteLine("2. Registrar reserva (validar cupo)");
            Console.WriteLine("3. Cancelar reserva");
            Console.WriteLine("4. Listar reservas por turno");
            Console.WriteLine("5. Buscar reserva por nombre");
            Console.WriteLine("6. Calcular ingresos (Reportes)");
            Console.WriteLine("7. Salir");
            Console.Write("\nSelecciona una opción: ");
        }
        // Procesa la opción seleccionada
        static bool ProcesarOpcion(int opcion)
        {
            Console.Clear();
            switch (opcion)
            {
                case 1: MostrarCombos(); break;
                case 2: RegistrarReserva(); break;
                case 3: CancelarReserva(); break;
                case 4: ListarReservas(); break;
                case 5: BuscarReserva(); break;
                case 6: CalcularIngresos(); break;
                case 7: return false;
                default: Console.WriteLine("❌ Opción inválida."); break;
            }
            if (opcion != 7)
            {
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
            return true;
        }
        // Función 1: Mostrar menú de combos
        static void MostrarCombos()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("══════ MENÚ DE COMBOS ══════");
            Console.ResetColor();
            for (int i = 0; i < combos.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {combos[i]} - S/ {precios[i]:F2}");
            }
        }
        // Función 2: Registrar reserva (con validación de cupo y manejo de cadenas)
        static void RegistrarReserva()
        {
            Console.Write("Nombre completo del estudiante: ");
            string nombre = Console.ReadLine()?.Trim();

            // Easter Egg: Mensaje especial para Yajaira Cabellos
            if (nombre.ToLower().Contains("yajaira"))
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n ¡YAJAIRA DETECTADA! La jefa de reservas tiene acceso prioritario. 👑");
                Console.ResetColor();
                Thread.Sleep(1000);
            }
            Console.Write("Turno (0=Mañana, 1=Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno > 1)
            {
                Console.WriteLine(" Turno inválido."); return;
            }

            MostrarCombos();
            Console.Write("\nSelecciona el ID del combo (1-3): ");
            if (!int.TryParse(Console.ReadLine(), out int comboId) || comboId < 1 || comboId > combos.Length)
            {
                Console.WriteLine(" Combo inválido."); return;
            }

            // Buscar espacio disponible y validar cupo
            for (int i = 0; i < 20; i++)
            {
                if (reservas[turno, i] == "DISPONIBLE")
                {
                    // Manejo de cadenas: Nombre|Combo
                    reservas[turno, i] = "{nombre}|{combos[comboId - 1]}";
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n✓ Reserva #{i + 1} registrada en el turno de {nombresTurno[turno]} para {nombre}.");
                    Console.ResetColor();
                    return;
                }
            }

            // Si el bucle termina, no hay cupo
            Console.WriteLine($" No hay cupo disponible en el turno de {nombresTurno[turno]}. Límite de 20 reservas alcanzado.");
        }

        // Función 3: Cancelar reserva (por índice/número)
        static void CancelarReserva()
        {
            Console.Write("Turno (0=Mañana, 1=Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno > 1)
            {
                Console.WriteLine(" Turno inválido."); return;
            }

            Console.Write("Número de reserva a cancelar (1-20): ");
            if (!int.TryParse(Console.ReadLine(), out int numReserva) || numReserva < 1 || numReserva > 20)
            {
                Console.WriteLine(" Número de reserva inválido."); return;
            }

            int index = numReserva - 1;
            if (reservas[turno, index] == "DISPONIBLE")
            {
                Console.WriteLine("Esta reserva ya está disponible para el turno de {nombresTurno[turno]}.");
                return;
            }

            reservas[turno, index] = "DISPONIBLE";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n✓ Reserva #{numReserva} del turno de {nombresTurno[turno]} cancelada.");
            Console.ResetColor();
        }

        // Función 4: Listar reservas por turno
        static void ListarReservas()
        {
            Console.Write("Turno a listar (0=Mañana, 1=Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno > 1)
            {
                Console.WriteLine(" Turno inválido."); return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n═════ RESERVAS DEL TURNO: {nombresTurno[turno].ToUpper()} ═════");
            Console.ResetColor();

            for (int i = 0; i < 20; i++)
            {
                Console.Write("[{i + 1,2}] ");
                if (reservas[turno, i] == "DISPONIBLE")
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Disponible");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    string[] datos = reservas[turno, i].Split('|'); // Manejo de cadenas: Nombre|Combo
                    Console.WriteLine("{datos[0]} - {datos[1]}");
                }
                Console.ResetColor();
            }
        }
        // Función 5: Buscar reserva por nombre del estudiante
        static void BuscarReserva()
        {
            Console.Write("Ingrese parte del nombre del estudiante: ");
            string nombreBuscado = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

            bool encontrado = false;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n═════ RESULTADOS DE BÚSQUEDA ═════");
            Console.ResetColor();

            for (int t = 0; t < 2; t++)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (reservas[t, i] != "DISPONIBLE")
                    {
                        string[] datos = reservas[t, i].Split('|');
                        // Manejo de cadenas: búsqueda parcial e insensible a mayúsculas
                        if (datos[0].ToLower().Contains(nombreBuscado))
                        {
                            encontrado = true;
                            Console.WriteLine("\n[ENCONTRADO]");
                            Console.WriteLine("Turno: {nombresTurno[t]} | Reserva #{i + 1}");
                            Console.WriteLine("Estudiante: {datos[0]}");
                            Console.WriteLine("Combo: {datos[1]}");
                        }
                    }
                }
            }
            if (!encontrado)
            {
                Console.WriteLine($"\nNo se encontraron reservas que coincidan con '{nombreBuscado}'.");
            }
        }
        // Función 6: Calcular ingresos (por turno y totales)
        static void CalcularIngresos()
        {
            double totalManana = 0, totalTarde = 0;
            for (int t = 0; t < 2; t++)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (reservas[t, i] != "DISPONIBLE")
                    {
                        string[] datos = reservas[t, i].Split('|');
                        string combo = datos[1];
                        for (int c = 0; c < combos.Length; c++)
                        {
                            if (combos[c] == combo)
                            {
                                if (t == 0) totalManana += precios[c];
                                else totalTarde += precios[c];
                                break;
                            }
                        }
                    }
                }
            }
            double totalGlobal = totalManana + totalTarde;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("═════════ REPORTE DE INGRESOS ═════════");
            Console.ResetColor();
            Console.WriteLine("\n Ingresos Turno Mañana: S/ {totalManana:F2}");
            Console.WriteLine(" Ingresos Turno Tarde:  S/ {totalTarde:F2}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" TOTAL GLOBAL: S/ {totalGlobal:F2}");
            Console.ResetColor();
        }
        // Easter Egg: Mensajes aleatorios al salir
        static void MensajeDespedida()
        {
            Random rnd = new Random();
            string[] mensajes = {
                "Que la cafeína te acompañe...",
                "No olvides: compilar + café = éxito",
                "Yajaira Cabellos aprueba este sistema. Calificación: 20/20"
            };
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n" + mensajes[rnd.Next(mensajes.Length)]);
            Console.ResetColor();
        }
    }
}

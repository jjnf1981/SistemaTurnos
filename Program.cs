using System;

namespace SistemaTurnosClinica
{
    class Program
    {
        static void Main(string[] args)
        {
            GestionTurnos gestion = new GestionTurnos();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE TURNOS DE CLÍNICA ===\n");
                Console.WriteLine("1. Registrar turno");
                Console.WriteLine("2. Visualizar turnos");
                Console.WriteLine("3. Consultar por especialidad");
                Console.WriteLine("4. Mostrar reporte de resumen");
                Console.WriteLine("5. Salir");
                Console.WriteLine("\n====================================\n");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nOpción inválida, por favor seleccione una opción correcta.");
                    continue;
                }

                switch (opcion)
                {
                    case 1: gestion.RegistrarTurno(); break;
                    case 2: gestion.VisualizarTurnos(); break;
                    case 3: gestion.ConsultarPorEspecialidad(); break;
                    case 4: gestion.MostrarReporte(); break;
                    case 5: Console.WriteLine("\nSaliendo del Sistema...\n"); break;
                    default: Console.WriteLine("\nOpción no válida, por favor seleccione una opción correcta."); break;
                }
            } while (opcion != 5);
        }
    }
}
using System;

namespace SistemaTurnosClinica
{
    public class GestionTurnos
    {
        private Paciente[] turnos = new Paciente[50]; // VECTOR
        private int contador = 0;
        private int[,] disponibilidad = new int[5, 2]; // MATRIZ
        private string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes" };
        private string[] franjas = { "Mañana", "Tarde" };

        public GestionTurnos()
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 2; j++)
                    disponibilidad[i, j] = 5;
        }

        public void RegistrarTurno()
        {
            if (contador >= 50)
            {
                Console.WriteLine("\nNo hay espacio para más turnos.\n");
                return;
            }

            try
            {
                Paciente p = new Paciente();

                Console.Write("\nCédula: ");
                p.Cedula = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(p.Cedula)) throw new Exception("Cédula vacía.");

                Console.Write("Nombres: ");
                p.Nombres = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(p.Nombres)) throw new Exception("Nombres vacíos.");

                Console.Write("Edad: ");
                if (!int.TryParse(Console.ReadLine(), out int edad) || edad <= 0)
                    throw new Exception("Edad inválida.");
                p.Edad = edad;

                Console.Write("Especialidad: ");
                p.Especialidad = Console.ReadLine();

                Console.Write("Día (Lunes-Viernes): ");
                p.Dia = Console.ReadLine();
                int fila = Array.IndexOf(dias, p.Dia);
                if (fila == -1) throw new Exception("Día inválido.");

                Console.Write("Hora (Mañana/Tarde): ");
                p.Hora = Console.ReadLine();
                int col = Array.IndexOf(franjas, p.Hora);
                if (col == -1) throw new Exception("Franja inválida.");

                if (disponibilidad[fila, col] <= 0)
                    throw new Exception("No hay cupos disponibles en ese día y horario.");

                Console.Write("Valor consulta: ");
                if (!double.TryParse(Console.ReadLine(), out double valor) || valor <= 0)
                    throw new Exception("Valor inválido.");
                p.ValorConsulta = valor;

                Console.Write("¿Atención prioritaria? (s/n): ");
                string resp = Console.ReadLine().ToLower();
                p.Prioritaria = (resp == "s");

                turnos[contador] = p;
                contador++;
                disponibilidad[fila, col]--;

                Console.WriteLine("\nTurno registrado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
        }

        public void VisualizarTurnos()
        {
            if (contador == 0)
            {
                Console.WriteLine("\nNo hay turnos registrados.");
                return;
            }
            Console.WriteLine("\n--- LISTA DE TURNOS ---");
            for (int i = 0; i < contador; i++)
            {
                Paciente p = turnos[i];
                Console.WriteLine($"{i + 1}. {p.Nombres} (CI: {p.Cedula}) - {p.Edad} años - {p.Especialidad} - {p.Dia} {p.Hora} - ${p.ValorConsulta} - Prioritaria: {(p.Prioritaria ? "Sí" : "No")}");
            }
        }

        public void ConsultarPorEspecialidad()
        {
            Console.Write("\nIngrese especialidad a consultar: ");
            string esp = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < contador; i++)
            {
                if (turnos[i].Especialidad.Equals(esp, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"{turnos[i].Nombres} - {turnos[i].Dia} {turnos[i].Hora}");
                    encontrado = true;
                }
            }
            if (!encontrado) Console.WriteLine("\nNo se encontraron turnos para esa especialidad.");
        }

        public void MostrarReporte()
        {
            Console.WriteLine("\n--- DISPONIBILIDAD DE TURNOS ---");
            Console.WriteLine("Día\t\tMañana\tTarde");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"{dias[i]}\t\t{disponibilidad[i, 0]}\t{disponibilidad[i, 1]}");
            }
        }
    }
}
namespace SistemaTurnosClinica
{
    public class Paciente
    {
        private string cedula;
        private string nombres;
        private int edad;
        private string especialidad;
        private string dia;
        private string hora;
        private double valorConsulta;
        private bool prioritaria;

        public string Cedula { get => cedula; set => cedula = value; }
        public string Nombres { get => nombres; set => nombres = value; }
        public int Edad { get => edad; set => edad = value; }
        public string Especialidad { get => especialidad; set => especialidad = value; }
        public string Dia { get => dia; set => dia = value; }
        public string Hora { get => hora; set => hora = value; }
        public double ValorConsulta { get => valorConsulta; set => valorConsulta = value; }
        public bool Prioritaria { get => prioritaria; set => prioritaria = value; }
    }
}
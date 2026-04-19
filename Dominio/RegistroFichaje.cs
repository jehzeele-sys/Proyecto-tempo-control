// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Dominio
// Entidad: RegistroFichaje

namespace TempoControl.Domain
{
    public class RegistroFichaje
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }

        public RegistroFichaje() { }

        public RegistroFichaje(int id, int empleadoId, DateTime horaEntrada)
        {
            Id = id;
            EmpleadoId = empleadoId;
            HoraEntrada = horaEntrada;
            HoraSalida = null;
        }

        // Calcula las horas trabajadas. Retorna null si aún no hay salida.
        public double? HorasTrabajadas
        {
            get
            {
                if (HoraSalida.HasValue)
                    return (HoraSalida.Value - HoraEntrada).TotalHours;
                return null;
            }
        }

        public bool JornadaCompleta => HoraSalida.HasValue;

        public override string ToString()
        {
            string salida = HoraSalida.HasValue
                ? HoraSalida.Value.ToString("dd/MM/yyyy HH:mm")
                : "Pendiente";
            return $"ID:{Id} | Entrada: {HoraEntrada:dd/MM/yyyy HH:mm} | Salida: {salida}";
        }
    }
}
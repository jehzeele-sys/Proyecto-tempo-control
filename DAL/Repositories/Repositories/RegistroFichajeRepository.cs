// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Acceso a Datos (DAL)
// Implementación en Memoria: RegistroFichajeRepository

using TempoControl.Domain;

namespace TempoControl.DAL.Repositories
{
    public class RegistroFichajeRepository : IRegistroFichajeRepository
    {
        private readonly List<RegistroFichaje> _registros = new List<RegistroFichaje>();
        private int _nextId = 1;

        public void Agregar(RegistroFichaje registro)
        {
            registro.Id = _nextId++;
            _registros.Add(registro);
        }

        public RegistroFichaje? ObtenerPorId(int id)
        {
            return _registros.FirstOrDefault(r => r.Id == id);
        }

        public List<RegistroFichaje> ObtenerPorEmpleado(int empleadoId)
        {
            return _registros.Where(r => r.EmpleadoId == empleadoId).ToList();
        }

        public List<RegistroFichaje> ObtenerPorMesYAnio(int mes, int anio)
        {
            return _registros
                .Where(r => r.HoraEntrada.Month == mes && r.HoraEntrada.Year == anio)
                .ToList();
        }

        public void Actualizar(RegistroFichaje registro)
        {
            int index = _registros.FindIndex(r => r.Id == registro.Id);
            if (index >= 0)
                _registros[index] = registro;
        }

        public RegistroFichaje? ObtenerFichajeAbiertoDeHoy(int empleadoId)
        {
            DateTime hoy = DateTime.Today;
            return _registros.FirstOrDefault(r =>
                r.EmpleadoId == empleadoId &&
                r.HoraEntrada.Date == hoy &&
                !r.HoraSalida.HasValue);
        }
    }
}
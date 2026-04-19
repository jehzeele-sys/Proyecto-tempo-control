// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Acceso a Datos (DAL)
// Implementación en Memoria: EmpleadoRepository

using TempoControl.Domain;

namespace TempoControl.DAL.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly List<Empleado> _empleados = new List<Empleado>();

        public void Agregar(Empleado empleado)
        {
            _empleados.Add(empleado);
        }

        public Empleado? ObtenerPorId(int id)
        {
            return _empleados.FirstOrDefault(e => e.Id == id);
        }

        public List<Empleado> ObtenerTodos()
        {
            return new List<Empleado>(_empleados);
        }

        public void Actualizar(Empleado empleado)
        {
            int index = _empleados.FindIndex(e => e.Id == empleado.Id);
            if (index >= 0)
                _empleados[index] = empleado;
        }

        public void Desactivar(int id)
        {
            Empleado? empleado = _empleados.FirstOrDefault(e => e.Id == id);
            if (empleado != null)
                empleado.Activo = false;
        }
    }
}
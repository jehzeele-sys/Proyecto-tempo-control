// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Acceso a Datos (DAL)
// Interfaz: IEmpleadoRepository

using TempoControl.Domain;

namespace TempoControl.DAL.Repositories
{
    public interface IEmpleadoRepository
    {
        void Agregar(Empleado empleado);
        Empleado? ObtenerPorId(int id);
        List<Empleado> ObtenerTodos();
        void Actualizar(Empleado empleado);
        void Desactivar(int id);
    }
}
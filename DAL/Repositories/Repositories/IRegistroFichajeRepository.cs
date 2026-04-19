// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Acceso a Datos (DAL)
// Interfaz: IRegistroFichajeRepository

using TempoControl.Domain;

namespace TempoControl.DAL.Repositories
{
    public interface IRegistroFichajeRepository
    {
        void Agregar(RegistroFichaje registro);
        RegistroFichaje? ObtenerPorId(int id);
        List<RegistroFichaje> ObtenerPorEmpleado(int empleadoId);
        List<RegistroFichaje> ObtenerPorMesYAnio(int mes, int anio);
        void Actualizar(RegistroFichaje registro);
        RegistroFichaje? ObtenerFichajeAbiertoDeHoy(int empleadoId);
    }
}
// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Lógica de Negocio (BLL)
// Servicio: FichajeService

using TempoControl.DAL.Repositories;
using TempoControl.Domain;

namespace TempoControl.BLL
{
    public class ReporteMensualEmpleado
    {
        public int EmpleadoId { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public int TotalDiasTrabajados { get; set; }
        public double TotalHorasTrabajadas { get; set; }
    }

    public class FichajeService
    {
        private readonly IRegistroFichajeRepository _fichajeRepo;
        private readonly IEmpleadoRepository _empleadoRepo;

        public FichajeService(IRegistroFichajeRepository fichajeRepo, IEmpleadoRepository empleadoRepo)
        {
            _fichajeRepo  = fichajeRepo;
            _empleadoRepo = empleadoRepo;
        }

        public void RegistrarEntrada(int empleadoId)
        {
            Empleado? empleado = _empleadoRepo.ObtenerPorId(empleadoId);
            if (empleado == null)
                throw new InvalidOperationException($"No existe un empleado con ID {empleadoId}.");
            if (!empleado.Activo)
                throw new InvalidOperationException($"El empleado '{empleado.NombreCompleto}' está inactivo y no puede fichar.");

            RegistroFichaje? fichajeAbierto = _fichajeRepo.ObtenerFichajeAbiertoDeHoy(empleadoId);
            if (fichajeAbierto != null)
                throw new InvalidOperationException(
                    $"'{empleado.NombreCompleto}' ya registró entrada hoy a las {fichajeAbierto.HoraEntrada:HH:mm}. Debe registrar su salida primero.");

            RegistroFichaje nuevoRegistro = new RegistroFichaje
            {
                EmpleadoId  = empleadoId,
                HoraEntrada = DateTime.Now
            };

            _fichajeRepo.Agregar(nuevoRegistro);
        }

        public void RegistrarSalida(int empleadoId)
        {
            Empleado? empleado = _empleadoRepo.ObtenerPorId(empleadoId);
            if (empleado == null)
                throw new InvalidOperationException($"No existe un empleado con ID {empleadoId}.");

            RegistroFichaje? fichajeAbierto = _fichajeRepo.ObtenerFichajeAbiertoDeHoy(empleadoId);
            if (fichajeAbierto == null)
                throw new InvalidOperationException(
                    $"'{empleado.NombreCompleto}' no tiene una entrada registrada hoy. Debe registrar su entrada primero.");

            fichajeAbierto.HoraSalida = DateTime.Now;
            _fichajeRepo.Actualizar(fichajeAbierto);
        }

        public List<ReporteMensualEmpleado> GenerarReporteMensual(int mes, int anio)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe ser un valor entre 1 y 12.");
            if (anio < 2000 || anio > DateTime.Now.Year)
                throw new ArgumentException("El año indicado no es válido.");

            List<RegistroFichaje> registrosDelMes  = _fichajeRepo.ObtenerPorMesYAnio(mes, anio);
            List<Empleado>        todosLosEmpleados = _empleadoRepo.ObtenerTodos();

            var registrosAgrupados = registrosDelMes
                .Where(r => r.JornadaCompleta)
                .GroupBy(r => r.EmpleadoId);

            List<ReporteMensualEmpleado> reporte = new List<ReporteMensualEmpleado>();

            foreach (var grupo in registrosAgrupados)
            {
                Empleado? empleado = todosLosEmpleados.FirstOrDefault(e => e.Id == grupo.Key);
                if (empleado == null) continue;

                int    diasTrabajados = grupo.Select(r => r.HoraEntrada.Date).Distinct().Count();
                double totalHoras     = grupo.Sum(r => r.HorasTrabajadas ?? 0);

                reporte.Add(new ReporteMensualEmpleado
                {
                    EmpleadoId           = empleado.Id,
                    NombreEmpleado       = empleado.NombreCompleto,
                    TotalDiasTrabajados  = diasTrabajados,
                    TotalHorasTrabajadas = Math.Round(totalHoras, 2)
                });
            }

            return reporte.OrderBy(r => r.NombreEmpleado).ToList();
        }

        public List<RegistroFichaje> ObtenerFichajesDeEmpleado(int empleadoId)
        {
            return _fichajeRepo.ObtenerPorEmpleado(empleadoId);
        }
    }
}
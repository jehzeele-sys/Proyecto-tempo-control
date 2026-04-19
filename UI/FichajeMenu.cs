// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Presentación (UI)
// Menú: FichajeMenu

using TempoControl.BLL;
using TempoControl.Domain;

namespace TempoControl.UI
{
    public class FichajeMenu
    {
        private readonly FichajeService  _fichajeService;
        private readonly EmpleadoService _empleadoService;

        public FichajeMenu(FichajeService fichajeService, EmpleadoService empleadoService)
        {
            _fichajeService  = fichajeService;
            _empleadoService = empleadoService;
        }

        public void Mostrar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                ConsoleHelper.MostrarTitulo("REGISTRO DE FICHAJE");
                Console.WriteLine("  [1] Registrar Entrada (Ponchar entrada)");
                Console.WriteLine("  [2] Registrar Salida  (Ponchar salida)");
                Console.WriteLine("  [3] Ver fichajes de un empleado");
                Console.WriteLine("  [4] Generar Reporte Mensual");
                Console.WriteLine("  [0] Volver al menú principal");
                ConsoleHelper.MostrarSeparador();
                Console.Write("  Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? string.Empty;
                switch (opcion)
                {
                    case "1": RegistrarEntrada();      break;
                    case "2": RegistrarSalida();       break;
                    case "3": VerFichajesDeEmpleado(); break;
                    case "4": GenerarReporteMensual(); break;
                    case "0": salir = true;            break;
                    default:
                        ConsoleHelper.MostrarMensajeError("Opción no válida.");
                        ConsoleHelper.EsperarTecla();
                        break;
                }
            }
        }

        private void RegistrarEntrada()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("REGISTRAR HORA DE ENTRADA");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado");
                _fichajeService.RegistrarEntrada(id);
                ConsoleHelper.MostrarMensajeExito(
                    $"Entrada registrada a las {DateTime.Now:HH:mm:ss} del {DateTime.Now:dd/MM/yyyy}.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }

        private void RegistrarSalida()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("REGISTRAR HORA DE SALIDA");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado");
                _fichajeService.RegistrarSalida(id);
                ConsoleHelper.MostrarMensajeExito(
                    $"Salida registrada a las {DateTime.Now:HH:mm:ss} del {DateTime.Now:dd/MM/yyyy}.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }

        private void VerFichajesDeEmpleado()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("FICHAJES DE EMPLEADO");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado");
                Empleado empleado = _empleadoService.BuscarEmpleadoPorId(id);
                List<RegistroFichaje> fichajes = _fichajeService.ObtenerFichajesDeEmpleado(id);

                Console.WriteLine($"\n  Empleado: {empleado.NombreCompleto}");
                ConsoleHelper.MostrarSeparador();

                if (fichajes.Count == 0)
                {
                    ConsoleHelper.MostrarMensajeInfo("Este empleado no tiene fichajes registrados.");
                }
                else
                {
                    Console.WriteLine($"  {"ID",-5} {"Fecha",-15} {"Entrada",-10} {"Salida",-10} {"Horas",-10}");
                    ConsoleHelper.MostrarSeparador();
                    foreach (RegistroFichaje f in fichajes)
                    {
                        string salida = f.HoraSalida.HasValue ? f.HoraSalida.Value.ToString("HH:mm") : "Pendiente";
                        string horas  = f.HorasTrabajadas.HasValue ? $"{f.HorasTrabajadas.Value:F2}h" : "N/A";
                        Console.WriteLine($"  {f.Id,-5} {f.HoraEntrada:dd/MM/yyyy,-15} {f.HoraEntrada:HH:mm,-10} {salida,-10} {horas,-10}");
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }

        private void GenerarReporteMensual()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("REPORTE MENSUAL DE HORAS");
            try
            {
                int mes  = ConsoleHelper.LeerEntero("Mes (1-12)");
                int anio = ConsoleHelper.LeerEntero("Año (ej. 2025)");

                List<ReporteMensualEmpleado> reporte = _fichajeService.GenerarReporteMensual(mes, anio);

                string[] meses = { "", "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                                   "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

                Console.WriteLine($"\n  Período: {meses[mes]} {anio}");
                ConsoleHelper.MostrarSeparador();

                if (reporte.Count == 0)
                {
                    ConsoleHelper.MostrarMensajeInfo("No se encontraron registros completos para el período indicado.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  {"Empleado",-35} {"Días Trabajados",-18} {"Horas Totales",-15}");
                    Console.ResetColor();
                    ConsoleHelper.MostrarSeparador();

                    double totalGlobal = 0;
                    foreach (ReporteMensualEmpleado r in reporte)
                    {
                        Console.WriteLine($"  {r.NombreEmpleado,-35} {r.TotalDiasTrabajados,-18} {r.TotalHorasTrabajadas:F2}h");
                        totalGlobal += r.TotalHorasTrabajadas;
                    }

                    ConsoleHelper.MostrarSeparador();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"  Total empleados en el reporte: {reporte.Count}");
                    Console.WriteLine($"  Total global de horas:         {totalGlobal:F2}h");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }
    }
}
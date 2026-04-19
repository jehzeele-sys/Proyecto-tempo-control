// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Presentación (UI)
// Menú: GestionEmpleadosMenu

using TempoControl.BLL;
using TempoControl.Domain;

namespace TempoControl.UI
{
    public class GestionEmpleadosMenu
    {
        private readonly EmpleadoService _empleadoService;

        public GestionEmpleadosMenu(EmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        public void Mostrar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                ConsoleHelper.MostrarTitulo("GESTIÓN DE EMPLEADOS");
                Console.WriteLine("  [1] Registrar nuevo empleado");
                Console.WriteLine("  [2] Ver todos los empleados");
                Console.WriteLine("  [3] Buscar empleado por ID");
                Console.WriteLine("  [4] Actualizar datos de empleado");
                Console.WriteLine("  [5] Desactivar empleado");
                Console.WriteLine("  [0] Volver al menú principal");
                ConsoleHelper.MostrarSeparador();
                Console.Write("  Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? string.Empty;
                switch (opcion)
                {
                    case "1": RegistrarEmpleado();    break;
                    case "2": VerTodosLosEmpleados(); break;
                    case "3": BuscarPorId();          break;
                    case "4": ActualizarEmpleado();   break;
                    case "5": DesactivarEmpleado();   break;
                    case "0": salir = true;           break;
                    default:
                        ConsoleHelper.MostrarMensajeError("Opción no válida.");
                        ConsoleHelper.EsperarTecla();
                        break;
                }
            }
        }

       private void RegistrarEmpleado()
{
    Console.Clear();
    ConsoleHelper.MostrarTitulo("REGISTRAR NUEVO EMPLEADO");
    try
    {
        int    id       = ConsoleHelper.LeerEntero("ID del Empleado");
        string nombre   = ConsoleHelper.LeerTexto("Nombre Completo");
        string depto    = ConsoleHelper.LeerTexto("Departamento");
        string posicion = ConsoleHelper.LeerTexto("Posición");

        _empleadoService.CrearEmpleado(id, nombre, depto, posicion);
        ConsoleHelper.MostrarMensajeExito("Empleado registrado exitosamente.");
    }
    catch (Exception ex)
    {
        ConsoleHelper.MostrarMensajeError(ex.Message);
    }
    ConsoleHelper.EsperarTecla();
}

        private void VerTodosLosEmpleados()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("LISTADO DE EMPLEADOS");
            List<Empleado> empleados = _empleadoService.ObtenerTodosLosEmpleados();

            if (empleados.Count == 0)
            {
                ConsoleHelper.MostrarMensajeInfo("No hay empleados registrados en el sistema.");
            }
            else
            {
                Console.WriteLine($"  {"ID",-5} {"Nombre",-30} {"Departamento",-20} {"Posición",-20} {"Estado",-10}");
                ConsoleHelper.MostrarSeparador();
                foreach (Empleado e in empleados)
                {
                    string estado = e.Activo ? "Activo" : "Inactivo";
                    Console.ForegroundColor = e.Activo ? ConsoleColor.White : ConsoleColor.DarkGray;
                    Console.WriteLine($"  {e.Id,-5} {e.NombreCompleto,-30} {e.Departamento,-20} {e.Posicion,-20} {estado,-10}");
                    Console.ResetColor();
                }
                Console.WriteLine($"\n  Total: {empleados.Count} empleado(s).");
            }
            ConsoleHelper.EsperarTecla();
        }

        private void BuscarPorId()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("BUSCAR EMPLEADO POR ID");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado");
                Empleado empleado = _empleadoService.BuscarEmpleadoPorId(id);
                ConsoleHelper.MostrarSeparador();
                Console.WriteLine($"  ID:           {empleado.Id}");
                Console.WriteLine($"  Nombre:       {empleado.NombreCompleto}");
                Console.WriteLine($"  Departamento: {empleado.Departamento}");
                Console.WriteLine($"  Posición:     {empleado.Posicion}");
                Console.WriteLine($"  Estado:       {(empleado.Activo ? "Activo" : "Inactivo")}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }

        private void ActualizarEmpleado()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("ACTUALIZAR EMPLEADO");
            ConsoleHelper.MostrarMensajeInfo("Deje en blanco los campos que no desee modificar.");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado a actualizar");
                Empleado actual = _empleadoService.BuscarEmpleadoPorId(id);
                Console.WriteLine($"\n  Empleado encontrado: {actual.NombreCompleto}");
                ConsoleHelper.MostrarSeparador();

                string nuevoNombre = ConsoleHelper.LeerTexto($"Nuevo Nombre      (actual: {actual.NombreCompleto})");
                string nuevoDepto  = ConsoleHelper.LeerTexto($"Nuevo Departamento(actual: {actual.Departamento})");
                string nuevaPos    = ConsoleHelper.LeerTexto($"Nueva Posición    (actual: {actual.Posicion})");

                _empleadoService.ActualizarEmpleado(id, nuevoNombre, nuevoDepto, nuevaPos);
                ConsoleHelper.MostrarMensajeExito("Datos del empleado actualizados correctamente.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.MostrarMensajeError(ex.Message);
            }
            ConsoleHelper.EsperarTecla();
        }

        private void DesactivarEmpleado()
        {
            Console.Clear();
            ConsoleHelper.MostrarTitulo("DESACTIVAR EMPLEADO");
            ConsoleHelper.MostrarMensajeInfo("El empleado será marcado como inactivo. Sus registros históricos se conservan.");
            try
            {
                int id = ConsoleHelper.LeerEntero("ID del Empleado a desactivar");
                Empleado empleado = _empleadoService.BuscarEmpleadoPorId(id);
                Console.Write($"\n  ¿Confirma desactivar a '{empleado.NombreCompleto}'? (S/N): ");
                string confirm = Console.ReadLine() ?? string.Empty;
                if (confirm.Trim().ToUpper() == "S")
                {
                    _empleadoService.DesactivarEmpleado(id);
                    ConsoleHelper.MostrarMensajeExito("Empleado desactivado exitosamente.");
                }
                else
                {
                    ConsoleHelper.MostrarMensajeInfo("Operación cancelada.");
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
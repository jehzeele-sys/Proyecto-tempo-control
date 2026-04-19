// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Lógica de Negocio (BLL)
// Servicio: EmpleadoService

using TempoControl.DAL.Repositories;
using TempoControl.Domain;

namespace TempoControl.BLL
{
    public class EmpleadoService
    {
        private readonly IEmpleadoRepository _empleadoRepo;

        public EmpleadoService(IEmpleadoRepository empleadoRepo)
        {
            _empleadoRepo = empleadoRepo;
        }

        // RF-01: Crea un nuevo empleado con el ID ingresado por el usuario.
        public void CrearEmpleado(int id, string nombreCompleto, string departamento, string posicion)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser un número mayor a 0.");
            if (_empleadoRepo.ObtenerPorId(id) != null)
                throw new ArgumentException($"Ya existe un empleado con el ID {id}.");
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new ArgumentException("El nombre completo es obligatorio.");
            if (string.IsNullOrWhiteSpace(departamento))
                throw new ArgumentException("El departamento es obligatorio.");
            if (string.IsNullOrWhiteSpace(posicion))
                throw new ArgumentException("La posición es obligatoria.");

            Empleado nuevoEmpleado = new Empleado
            {
                Id             = id,
                NombreCompleto = nombreCompleto.Trim(),
                Departamento   = departamento.Trim(),
                Posicion       = posicion.Trim(),
                Activo         = true
            };

            _empleadoRepo.Agregar(nuevoEmpleado);
        }

        public List<Empleado> ObtenerTodosLosEmpleados()
        {
            return _empleadoRepo.ObtenerTodos();
        }

        public Empleado BuscarEmpleadoPorId(int id)
        {
            Empleado? empleado = _empleadoRepo.ObtenerPorId(id);
            if (empleado == null)
                throw new InvalidOperationException($"No se encontró ningún empleado con ID {id}.");
            return empleado;
        }

        public void ActualizarEmpleado(int id, string nuevoNombre, string nuevoDepartamento, string nuevaPosicion)
        {
            Empleado empleado = BuscarEmpleadoPorId(id);

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
                empleado.NombreCompleto = nuevoNombre.Trim();
            if (!string.IsNullOrWhiteSpace(nuevoDepartamento))
                empleado.Departamento = nuevoDepartamento.Trim();
            if (!string.IsNullOrWhiteSpace(nuevaPosicion))
                empleado.Posicion = nuevaPosicion.Trim();

            _empleadoRepo.Actualizar(empleado);
        }

        public void DesactivarEmpleado(int id)
        {
            Empleado empleado = BuscarEmpleadoPorId(id);
            if (!empleado.Activo)
                throw new InvalidOperationException($"El empleado '{empleado.NombreCompleto}' ya está inactivo.");

            _empleadoRepo.Desactivar(id);
        }
    }
}
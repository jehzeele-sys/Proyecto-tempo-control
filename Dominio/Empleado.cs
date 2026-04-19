// Jehzeel Jazer Estevez Rivera
// Matricula: 100722957
// TempoControl - Capa de Dominio
// Entidad: Empleado

namespace TempoControl.Domain
{
    public class Empleado
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Posicion { get; set; } = string.Empty;
        public bool Activo { get; set; }

        public Empleado()
        {
            Activo = true;
        }

        public Empleado(int id, string nombreCompleto, string departamento, string posicion)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Departamento = departamento;
            Posicion = posicion;
            Activo = true;
        }

        public override string ToString()
        {
            string estado = Activo ? "Activo" : "Inactivo";
            return $"[{Id}] {NombreCompleto} | Depto: {Departamento} | Pos: {Posicion} | Estado: {estado}";
        }
    }
}
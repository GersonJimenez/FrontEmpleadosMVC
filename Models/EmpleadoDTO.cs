public class EmpleadoDTO
{
    public int IdEmpleado { get; set; }
    public string NombreCompleto { get; set; }
    public int? Puesto { get; set; }
    public string? PuestoDescripcion { get; set; }
    public int? IdJefe { get; set; }
        
        public List<EmpleadoDTO> Subordinados { get; set; } = new();
    }
namespace FrontEmpleadosMVC.Models
{
    public class Empleado
    {
        public int? Id { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateTime Fecha_Contratacion { get; set; }
        public DateTime Fecha_Nacimien { get; set; }
        
        public int? puesto_Id { get; set; }
    }
}
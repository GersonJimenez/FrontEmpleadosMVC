public class EmpleadoArbolVM
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; }
    public string Puesto { get; set; }
    public int? IdJefe { get; set; } // Para armar la jerarquía
    public List<EmpleadoArbolVM> Subordinados { get; set; } = new();
}
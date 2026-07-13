namespace proyecto_zoologico.Models;

public partial class Zona
{
    public int id_zona { get; set; }
    public string nombre { get; set; } = null!;
    public string tipo_habitad { get; set; } = null!;
    public int capacidad { get; set; }
    public string ubicacion { get; set; } = null!;
    public string estado { get; set; } = null!;
}

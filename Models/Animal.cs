namespace proyecto_zoologico.Models;

public partial class Animal
{
    public int id_animal { get; set; }
    public string nombre { get; set; } = null!;
    public string especie { get; set; } = null!;
    public string? raza { get; set; }
    public DateTime fecha_nacimiento { get; set; }
    public DateTime fecha_ingreso { get; set; }
    public string estado_salud { get; set; } = null!;
    public int zona_id { get; set; }
    public TimeSpan horario_activo { get; set; }
    public TimeSpan horario_siesta { get; set; }
}

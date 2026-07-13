namespace proyecto_zoologico.Models;

public partial class Visita
{
    public int id_visita { get; set; }
    public string codigo_boleto { get; set; } = null!;
    public int boleto_tipo { get; set; }
    public int aforo_id { get; set; }
    public string nombre { get; set; } = null!;
    public string apellido { get; set; } = null!;
    public int cedula { get; set; }
    public DateTime fecha_entrada { get; set; }
    public DateTime? fecha_salida { get; set; }
    public string estado { get; set; } = null!;
}

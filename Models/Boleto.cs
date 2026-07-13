namespace proyecto_zoologico.Models;

public partial class Boleto
{
    public int id_boleto { get; set; }
    public string nombre { get; set; } = null!;
    public string descripcion { get; set; } = null!;
    public int costo { get; set; }
    public string estado { get; set; } = null!;
}

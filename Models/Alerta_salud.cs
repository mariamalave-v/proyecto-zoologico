using System;
using System.Collections.Generic;

namespace proyecto_zoologico.Models;

public partial class Alerta_salud
{
    public int id_alerta { get; set; }

    public int animal_id { get; set; }

    public int cuidador_id { get; set; }

    public DateTime fecha_hora { get; set; }

    public string descripcion { get; set; } = null!;

    public string estado { get; set; } = null!;
}

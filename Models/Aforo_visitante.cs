using System;
using System.Collections.Generic;

namespace proyecto_zoologico.Models;

public partial class Aforo_visitante
{
    public int id_aforo { get; set; }

    public int zona_id { get; set; }

    public int capacidad_max { get; set; }

    public int personas_actual { get; set; }

    public string estado { get; set; } = null!;
}

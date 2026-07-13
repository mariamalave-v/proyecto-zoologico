using System;
using System.Collections.Generic;

namespace proyecto_zoologico.Models;

public partial class Tratamiento
{
    public int id_tratamiento { get; set; }

    public int alerta_id { get; set; }

    public int veterinario_id { get; set; }

    public string diagnostico { get; set; } = null!;

    public string plan_cuidado { get; set; } = null!;

    public string estado { get; set; } = null!;
}

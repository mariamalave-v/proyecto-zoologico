using System;
using System.Collections.Generic;

namespace proyecto_zoologico.Models;

public partial class Horario_necesidad
{
    public int id_necesidad { get; set; }

    public int animal_id { get; set; }

    public int personal_id { get; set; }

    public string tipo_necesidad { get; set; } = null!;

    public string frecuencia { get; set; } = null!;

    public DateTime hora_inicio { get; set; }

    public DateTime hora_fin { get; set; }

    public string? detalles { get; set; }

    public string estado { get; set; } = null!;
}

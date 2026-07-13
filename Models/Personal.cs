using System;
using System.Collections.Generic;

namespace proyecto_zoologico.Models;

public partial class Personal
{
    public int id_personal { get; set; }

    public string nombre { get; set; } = null!;

    public string apellido { get; set; } = null!;

    public string especialidad { get; set; } = null!;

    public string? contacto { get; set; }

    public string email { get; set; } = null!;

    public string contrasena { get; set; } = null!;

    public string rol { get; set; } = null!;

    public string? estado { get; set; }
}

using System;
using System.Collections.Generic;

namespace ExampleWPF.Models.Entities;

public partial class Libro
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdAutor { get; set; }

    public DateTime FechaPublicacion { get; set; }

    public virtual Autor IdAutorNavigation { get; set; } = null!;
}

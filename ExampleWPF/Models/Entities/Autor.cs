using System;
using System.Collections.Generic;

namespace ExampleWPF.Models.Entities;

public partial class Autor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public virtual ICollection<Libro> Libro { get; set; } = new List<Libro>();
}

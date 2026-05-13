using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class Prova
{
    public int Id { get; set; }

    public string? Nome { get; set; }

    public int? Durata { get; set; }
}

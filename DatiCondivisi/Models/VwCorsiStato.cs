using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class VwCorsiStato
{
    public string? Nome { get; set; }

    public int? TotaleStudenti { get; set; }

    public string StatoCorso { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class VwStudentiStato
{
    public int StudenteId { get; set; }

    public string NomeStudente { get; set; } = null!;

    public string Stato { get; set; } = null!;
}

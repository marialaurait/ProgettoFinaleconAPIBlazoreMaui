using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class Corsi
{
    public int CorsoId { get; set; }

    public string? Nome { get; set; }

    public string? Descrizione { get; set; }

    public int? Crediti { get; set; }

    public int? Durata { get; set; }

    public virtual ICollection<DocentiCorsi> DocentiCorsis { get; set; } = new List<DocentiCorsi>();

    public virtual ICollection<Iscrizioni> Iscrizionis { get; set; } = new List<Iscrizioni>();

    public virtual ICollection<Lezioni> Lezionis { get; set; } = new List<Lezioni>();
}

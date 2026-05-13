using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class Iscrizioni
{
    public int IscrizioniId { get; set; }

    public int StudenteId { get; set; }

    public int CorsoId { get; set; }

    public DateOnly? DataIscrizione { get; set; }

    public virtual Corsi Corso { get; set; } = null!;

    public virtual Studenti Studente { get; set; } = null!;
}

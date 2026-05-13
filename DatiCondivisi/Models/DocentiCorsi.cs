using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class DocentiCorsi
{
    public int DocenteCorsoId { get; set; }

    public int DocenteId { get; set; }

    public int CorsoId { get; set; }

    public virtual Corsi Corso { get; set; } = null!;

    public virtual Docenti Docente { get; set; } = null!;
}

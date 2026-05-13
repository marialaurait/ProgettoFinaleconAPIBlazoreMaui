using System;
using System.Collections.Generic;

namespace DatiCondivisi.Models;

public partial class VwStudenti
{
    public string NomeStudente { get; set; } = null!;

    public string DataNascita { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string CodiceFiscale { get; set; } = null!;
}

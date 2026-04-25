using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Keyless]
public partial class vAutomovil
{
    public int CodigoAutomovil { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? Placa { get; set; }

    public int Modelo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Marca { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Linea { get; set; }
}

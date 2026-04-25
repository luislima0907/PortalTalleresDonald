using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Keyless]
public partial class EjemploTransaccion
{
    public int? Correlativo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaTransaccion { get; set; }
}

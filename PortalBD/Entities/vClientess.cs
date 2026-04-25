using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Keyless]
public partial class vClientess
{
    public int CodigoCliente { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? NombreEmpleado { get; set; }
}

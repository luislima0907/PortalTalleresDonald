using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Keyless]
public partial class vProveedores
{
    public int CodigoProveedor { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? NIT { get; set; }
}

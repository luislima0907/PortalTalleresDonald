using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoSucursal", "CodigoSucursalTelefono")]
[Index("CodigoTipoTelefono", Name = "IX_Relationship12")]
public partial class SucursalTelefono
{
    [Key]
    public int CodigoSucursal { get; set; }

    [Key]
    public int CodigoSucursalTelefono { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Numero { get; set; }

    public short? CodigoTipoTelefono { get; set; }
}

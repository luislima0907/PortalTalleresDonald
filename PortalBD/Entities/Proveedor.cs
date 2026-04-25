using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoSocio", Name = "IX_Relationship33")]
public partial class Proveedor
{
    [Key]
    public int CodigoProveedor { get; set; }

    public int? CodigoSocio { get; set; }

    [ForeignKey("CodigoSocio")]
    [InverseProperty("Proveedor")]
    public virtual SocioNegocio? CodigoSocioNavigation { get; set; }

    [InverseProperty("CodigoProveedoreNavigation")]
    public virtual ICollection<Cotizacion> Cotizacion { get; set; } = new List<Cotizacion>();
}

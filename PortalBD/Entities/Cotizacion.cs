using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroRequision", "NumeroCotizacion")]
[Index("CodigoProveedore", Name = "IX_Relationship38")]
public partial class Cotizacion
{
    [Key]
    public int NumeroRequision { get; set; }

    [Key]
    public int NumeroCotizacion { get; set; }

    public DateOnly? FechaCotizacion { get; set; }

    public int? CodigoProveedore { get; set; }

    [ForeignKey("CodigoProveedore")]
    [InverseProperty("Cotizacion")]
    public virtual Proveedor? CodigoProveedoreNavigation { get; set; }

    [InverseProperty("Cotizacion")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacion { get; set; } = new List<DetalleCotizacion>();

    [ForeignKey("NumeroRequision")]
    [InverseProperty("Cotizacion")]
    public virtual Requisicion NumeroRequisionNavigation { get; set; } = null!;

    [InverseProperty("Cotizacion")]
    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();
}

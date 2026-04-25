using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroRequision", "NumeroCotizacion", "LineaCotizacion")]
[Index("CodigoMaterial", Name = "IX_Relationship37")]
public partial class DetalleCotizacion
{
    [Key]
    public int NumeroRequision { get; set; }

    [Key]
    public int NumeroCotizacion { get; set; }

    [Key]
    public int LineaCotizacion { get; set; }

    public int? CodigoMaterial { get; set; }

    [Column(TypeName = "numeric(14, 2)")]
    public decimal Unidades { get; set; }

    [Column(TypeName = "money")]
    public decimal PrecioCompra { get; set; }

    [ForeignKey("CodigoMaterial")]
    [InverseProperty("DetalleCotizacion")]
    public virtual Material? CodigoMaterialNavigation { get; set; }

    [ForeignKey("NumeroRequision, NumeroCotizacion")]
    [InverseProperty("DetalleCotizacion")]
    public virtual Cotizacion Cotizacion { get; set; } = null!;
}

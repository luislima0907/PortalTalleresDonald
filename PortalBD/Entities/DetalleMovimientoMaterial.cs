using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoMaterial", Name = "IX_Relationship47")]
public partial class DetalleMovimientoMaterial
{
    [Key]
    public int NumeroMovimiento { get; set; }

    public int? CodigoMaterial { get; set; }

    public int? LineaDetalleMovimiento { get; set; }

    [Column(TypeName = "numeric(14, 2)")]
    public decimal Unidades { get; set; }

    [ForeignKey("CodigoMaterial")]
    [InverseProperty("DetalleMovimientoMaterial")]
    public virtual Material? CodigoMaterialNavigation { get; set; }

    [ForeignKey("NumeroMovimiento")]
    [InverseProperty("DetalleMovimientoMaterial")]
    public virtual MovimientoMaterial NumeroMovimientoNavigation { get; set; } = null!;
}

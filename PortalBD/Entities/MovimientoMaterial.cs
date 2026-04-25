using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoBodega", "CodigoSucursal", Name = "IX_Relationship44")]
[Index("CodigoTipoMovimiento", Name = "IX_Relationship45")]
public partial class MovimientoMaterial
{
    public int? CodigoSucursal { get; set; }

    public int? CodigoBodega { get; set; }

    [Key]
    public int NumeroMovimiento { get; set; }

    public DateOnly? FechaMovimiento { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Referencia { get; set; }

    public int? CodigoTipoMovimiento { get; set; }

    [ForeignKey("CodigoBodega, CodigoSucursal")]
    [InverseProperty("MovimientoMaterial")]
    public virtual Bodega? Bodega { get; set; }

    [ForeignKey("CodigoTipoMovimiento")]
    [InverseProperty("MovimientoMaterial")]
    public virtual TipoMovimiento? CodigoTipoMovimientoNavigation { get; set; }

    [InverseProperty("NumeroMovimientoNavigation")]
    public virtual DetalleMovimientoMaterial? DetalleMovimientoMaterial { get; set; }
}

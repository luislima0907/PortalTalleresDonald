using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("IdDetalleVenta", "IdVenta")]
[Index("IdVenta", Name = "IX_DetalleVenta_IdVenta")]
public partial class DetalleVenta
{
    [Key]
    public int IdDetalleVenta { get; set; }

    [Key]
    public int IdVenta { get; set; }

    public int NumeroManoDeObra { get; set; }

    public int NumeroOrden { get; set; }

    public int NumeroDetalleMaterial { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "money")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "money")]
    public decimal Subtotal { get; set; }

    [ForeignKey("NumeroManoDeObra, NumeroOrden, NumeroDetalleMaterial")]
    [InverseProperty("DetalleVenta")]
    public virtual DetalleMaterial DetalleMaterial { get; set; } = null!;

    [ForeignKey("IdVenta")]
    [InverseProperty("DetalleVenta")]
    public virtual Ventas IdVentaNavigation { get; set; } = null!;
}

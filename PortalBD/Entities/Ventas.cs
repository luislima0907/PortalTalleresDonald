using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoCliente", Name = "IX_Ventas_Cliente")]
[Index("SerieDocumento", "NumeroDocumento", "CodigoTipoDocumentoFiscal", Name = "IX_Ventas_DocumentoFiscal")]
[Index("FechaVenta", Name = "IX_Ventas_Fecha")]
[Index("CodigoSucursal", Name = "IX_Ventas_Sucursal")]
[Index("CodigoTaller", Name = "IX_Ventas_Taller")]
public partial class Ventas
{
    [Key]
    public int IdVenta { get; set; }

    public int? CodigoSucursal { get; set; }

    public int? CodigoTaller { get; set; }

    public int? CodigoCliente { get; set; }

    public int? CodigoTipoDocumentoFiscal { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? SerieDocumento { get; set; }

    public int? NumeroDocumento { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Estado { get; set; }

    public DateOnly FechaVenta { get; set; }

    [ForeignKey("CodigoCliente")]
    [InverseProperty("Ventas")]
    public virtual Cliente? CodigoClienteNavigation { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("Ventas")]
    public virtual Sucursal? CodigoSucursalNavigation { get; set; }

    [ForeignKey("CodigoTaller")]
    [InverseProperty("Ventas")]
    public virtual Taller? CodigoTallerNavigation { get; set; }

    [InverseProperty("IdVentaNavigation")]
    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    [ForeignKey("SerieDocumento, NumeroDocumento, CodigoTipoDocumentoFiscal")]
    [InverseProperty("Ventas")]
    public virtual DocumentoFiscal? DocumentoFiscal { get; set; }
}

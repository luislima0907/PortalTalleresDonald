using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroManoDeObra", "NumeroOrden", "NumeroDetalleMaterial")]
[Index("CodigoMaterial", Name = "IX_Relationship27")]
public partial class DetalleMaterial
{
    [Key]
    public int NumeroOrden { get; set; }

    [Key]
    public int NumeroManoDeObra { get; set; }

    public int? CodigoMaterial { get; set; }

    [Key]
    public int NumeroDetalleMaterial { get; set; }

    [Column(TypeName = "numeric(14, 2)")]
    public decimal? Unidades { get; set; }

    [Column(TypeName = "money")]
    public decimal? PrecioVenta { get; set; }

    [ForeignKey("CodigoMaterial")]
    [InverseProperty("DetalleMaterial")]
    public virtual Material? CodigoMaterialNavigation { get; set; }

    [ForeignKey("NumeroManoDeObra, NumeroOrden")]
    [InverseProperty("DetalleMaterial")]
    public virtual DetalleManoDeObra DetalleManoDeObra { get; set; } = null!;

    [InverseProperty("DetalleMaterial")]
    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();
}

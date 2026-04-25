using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("LineaPedido", "NumeroPedido")]
[Index("CodigoMaterial", Name = "IX_Relationship42")]
public partial class DetallePedido
{
    [Key]
    public int NumeroPedido { get; set; }

    [Key]
    public int LineaPedido { get; set; }

    public int? CodigoMaterial { get; set; }

    [Column(TypeName = "numeric(14, 2)")]
    public decimal? Unidades { get; set; }

    [Column(TypeName = "numeric(14, 2)")]
    public decimal? UnidadesRecibidas { get; set; }

    [Column(TypeName = "money")]
    public decimal? PrecioCompra { get; set; }

    [ForeignKey("CodigoMaterial")]
    [InverseProperty("DetallePedido")]
    public virtual Material? CodigoMaterialNavigation { get; set; }

    [ForeignKey("NumeroPedido")]
    [InverseProperty("DetallePedido")]
    public virtual Pedido NumeroPedidoNavigation { get; set; } = null!;
}

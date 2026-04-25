using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("NumeroRequision", "NumeroCotizacion", Name = "IX_Relationship40")]
public partial class Pedido
{
    public int? NumeroRequision { get; set; }

    public int? NumeroCotizacion { get; set; }

    [Key]
    public int NumeroPedido { get; set; }

    [ForeignKey("NumeroRequision, NumeroCotizacion")]
    [InverseProperty("Pedido")]
    public virtual Cotizacion? Cotizacion { get; set; }

    [InverseProperty("NumeroPedidoNavigation")]
    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();
}

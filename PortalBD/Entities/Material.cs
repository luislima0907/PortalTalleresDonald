using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class Material
{
    [Key]
    public int CodigoMaterial { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal PrecioCosto { get; set; }

    [Column(TypeName = "money")]
    public decimal PrecioVenta { get; set; }

    [Column(TypeName = "numeric(14, 4)")]
    public decimal Saldo { get; set; }

    [InverseProperty("CodigoMaterialNavigation")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacion { get; set; } = new List<DetalleCotizacion>();

    [InverseProperty("CodigoMaterialNavigation")]
    public virtual ICollection<DetalleMaterial> DetalleMaterial { get; set; } = new List<DetalleMaterial>();

    [InverseProperty("CodigoMaterialNavigation")]
    public virtual ICollection<DetalleMovimientoMaterial> DetalleMovimientoMaterial { get; set; } = new List<DetalleMovimientoMaterial>();

    [InverseProperty("CodigoMaterialNavigation")]
    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();
}

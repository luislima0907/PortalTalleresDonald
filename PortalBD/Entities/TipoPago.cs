using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoPago
{
    [Key]
    public int CodigoTipoPago { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("CodigoTipoPagoNavigation")]
    public virtual ICollection<DetallePago> DetallePago { get; set; } = new List<DetallePago>();
}

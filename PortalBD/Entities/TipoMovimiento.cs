using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoMovimiento
{
    [Key]
    public int CodigoTipoMovimiento { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    public byte Naturaleza { get; set; }

    [InverseProperty("CodigoTipoMovimientoNavigation")]
    public virtual ICollection<MovimientoMaterial> MovimientoMaterial { get; set; } = new List<MovimientoMaterial>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoMovimientoNomina
{
    [Key]
    public short CodigoTipoMovimientoNomina { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    public short Naturaleza { get; set; }

    public bool AfectoIGSS { get; set; }

    public bool AfectoISR { get; set; }

    [InverseProperty("CodigoTipoMovimientoNominaNavigation")]
    public virtual ICollection<DetalleNomina> DetalleNomina { get; set; } = new List<DetalleNomina>();
}

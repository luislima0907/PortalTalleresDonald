using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class PuestoTrabajo
{
    [Key]
    public short CodigoPuestoTrabajo { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("CodigoPuestoTrabajoNavigation")]
    public virtual ICollection<ContratroTrabajo> ContratroTrabajo { get; set; } = new List<ContratroTrabajo>();
}

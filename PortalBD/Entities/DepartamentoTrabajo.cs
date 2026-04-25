using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class DepartamentoTrabajo
{
    [Key]
    public short CodigoDepartamentoTrabajo { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("CodigoDepartamentoTrabajoNavigation")]
    public virtual ICollection<ContratroTrabajo> ContratroTrabajo { get; set; } = new List<ContratroTrabajo>();
}

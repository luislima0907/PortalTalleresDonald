using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoDiagnostico
{
    [Key]
    public int CodigoDiagnostico { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    [InverseProperty("CodigoDiagnosticoNavigation")]
    public virtual ICollection<Diagnostico> Diagnostico { get; set; } = new List<Diagnostico>();
}

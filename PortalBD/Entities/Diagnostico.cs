using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("NumeroCita", Name = "IX_Relationship21")]
[Index("CodigoDiagnostico", Name = "IX_Relationship22")]
public partial class Diagnostico
{
    [Key]
    public int NumeroDiagnostico { get; set; }

    public int NumeroCita { get; set; }

    public int? CodigoDiagnostico { get; set; }

    [ForeignKey("CodigoDiagnostico")]
    [InverseProperty("Diagnostico")]
    public virtual TipoDiagnostico? CodigoDiagnosticoNavigation { get; set; }

    [ForeignKey("NumeroCita")]
    [InverseProperty("Diagnostico")]
    public virtual Cita NumeroCitaNavigation { get; set; } = null!;
}

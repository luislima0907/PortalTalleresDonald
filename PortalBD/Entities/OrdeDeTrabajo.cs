using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("Estado", Name = "IX_OrdeDeTrabajo_Estado")]
[Index("NumeroCita", Name = "IX_Relationship23")]
public partial class OrdeDeTrabajo
{
    [Key]
    public int NumeroOrden { get; set; }

    public DateOnly FechaOrden { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Estado { get; set; }

    public int? NumeroCita { get; set; }

    [InverseProperty("NumeroOrdenNavigation")]
    public virtual ICollection<DetalleManoDeObra> DetalleManoDeObra { get; set; } = new List<DetalleManoDeObra>();

    [ForeignKey("NumeroCita")]
    [InverseProperty("OrdeDeTrabajo")]
    public virtual Cita? NumeroCitaNavigation { get; set; }
}

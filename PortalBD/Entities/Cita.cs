using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoSucursal", Name = "IX_Relationship17")]
[Index("CodigoCliente", Name = "IX_Relationship18")]
[Index("CodigoEmpleado", Name = "IX_Relationship19")]
[Index("CodigoAutomovil", Name = "IX_Relationship20")]
public partial class Cita
{
    [Key]
    public int NumeroCita { get; set; }

    public int? CodigoSucursal { get; set; }

    public int? CodigoCliente { get; set; }

    public DateOnly? FechaCita { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaRecepcion { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Observaciones { get; set; }

    public int? CodigoEmpleado { get; set; }

    public int? CodigoAutomovil { get; set; }

    [ForeignKey("CodigoAutomovil")]
    [InverseProperty("Cita")]
    public virtual Automovil? CodigoAutomovilNavigation { get; set; }

    [ForeignKey("CodigoCliente")]
    [InverseProperty("Cita")]
    public virtual Cliente? CodigoClienteNavigation { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("Cita")]
    public virtual Empleado? CodigoEmpleadoNavigation { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("Cita")]
    public virtual Sucursal? CodigoSucursalNavigation { get; set; }

    [InverseProperty("NumeroCitaNavigation")]
    public virtual ICollection<Diagnostico> Diagnostico { get; set; } = new List<Diagnostico>();

    [InverseProperty("NumeroCitaNavigation")]
    public virtual ICollection<OrdeDeTrabajo> OrdeDeTrabajo { get; set; } = new List<OrdeDeTrabajo>();
}

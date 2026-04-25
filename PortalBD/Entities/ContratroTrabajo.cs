using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroContrato", "CodigoTaller", "CodigoEmpleado")]
[Index("CodigoDepartamentoTrabajo", Name = "IX_Relationship58")]
[Index("CodigoPuestoTrabajo", Name = "IX_Relationship59")]
public partial class ContratroTrabajo
{
    public DateOnly? FechaEmision { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [Key]
    public int CodigoTaller { get; set; }

    [Key]
    public int CodigoEmpleado { get; set; }

    [Key]
    public int NumeroContrato { get; set; }

    public short? CodigoDepartamentoTrabajo { get; set; }

    public short? CodigoPuestoTrabajo { get; set; }

    [ForeignKey("CodigoDepartamentoTrabajo")]
    [InverseProperty("ContratroTrabajo")]
    public virtual DepartamentoTrabajo? CodigoDepartamentoTrabajoNavigation { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("ContratroTrabajo")]
    public virtual Empleado CodigoEmpleadoNavigation { get; set; } = null!;

    [ForeignKey("CodigoPuestoTrabajo")]
    [InverseProperty("ContratroTrabajo")]
    public virtual PuestoTrabajo? CodigoPuestoTrabajoNavigation { get; set; }

    [ForeignKey("CodigoTaller")]
    [InverseProperty("ContratroTrabajo")]
    public virtual Taller CodigoTallerNavigation { get; set; } = null!;
}

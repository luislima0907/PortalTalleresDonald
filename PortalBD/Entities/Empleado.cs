using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoSocio", Name = "IX_Relationship6")]
public partial class Empleado
{
    [Key]
    public int CodigoEmpleado { get; set; }

    public int? CodigoSocio { get; set; }

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [ForeignKey("CodigoSocio")]
    [InverseProperty("Empleado")]
    public virtual SocioNegocio? CodigoSocioNavigation { get; set; }

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<ContratroTrabajo> ContratroTrabajo { get; set; } = new List<ContratroTrabajo>();

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<DetalleManoDeObra> DetalleManoDeObra { get; set; } = new List<DetalleManoDeObra>();

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<DetalleNomina> DetalleNomina { get; set; } = new List<DetalleNomina>();

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<NominaResumen> NominaResumen { get; set; } = new List<NominaResumen>();

    [InverseProperty("CodigoEmpleadoNavigation")]
    public virtual ICollection<Requisicion> Requisicion { get; set; } = new List<Requisicion>();
}

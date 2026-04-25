using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoSucursal", Name = "IX_Relationship34")]
[Index("CodigoEmpleado", Name = "IX_Relationship48")]
public partial class Requisicion
{
    [Key]
    public int NumeroRequision { get; set; }

    public DateOnly? FechaRequisicion { get; set; }

    public int? CodigoSucursal { get; set; }

    public int? CodigoEmpleado { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("Requisicion")]
    public virtual Empleado? CodigoEmpleadoNavigation { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("Requisicion")]
    public virtual Sucursal? CodigoSucursalNavigation { get; set; }

    [InverseProperty("NumeroRequisionNavigation")]
    public virtual ICollection<Cotizacion> Cotizacion { get; set; } = new List<Cotizacion>();
}

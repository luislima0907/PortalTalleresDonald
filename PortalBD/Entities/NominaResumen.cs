using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroResumen", "CodigoNomina", "CodigoSucursal")]
[Index("CodigoEmpleado", Name = "IX_Relationship55")]
public partial class NominaResumen
{
    [Key]
    public int CodigoNomina { get; set; }

    [Key]
    public short NumeroResumen { get; set; }

    public int? CodigoEmpleado { get; set; }

    [Column(TypeName = "money")]
    public decimal? Salario { get; set; }

    [Column(TypeName = "money")]
    public decimal? AnticipoQuincenal { get; set; }

    [Column(TypeName = "money")]
    public decimal? BonificacionIncentivo { get; set; }

    [Column(TypeName = "money")]
    public decimal? Viatico { get; set; }

    [Column(TypeName = "money")]
    public decimal? OtrosIngresos { get; set; }

    [Column(TypeName = "money")]
    public decimal? TotalIngresos { get; set; }

    [Column(TypeName = "money")]
    public decimal? IGSS { get; set; }

    [Column(TypeName = "money")]
    public decimal? ISR { get; set; }

    [Column(TypeName = "money")]
    public decimal? SeguroMedico { get; set; }

    [Column(TypeName = "money")]
    public decimal? OtrosDescuentos { get; set; }

    [Column(TypeName = "money")]
    public decimal? TotalDescuentos { get; set; }

    [Column(TypeName = "money")]
    public decimal? Liquido { get; set; }

    [Key]
    public int CodigoSucursal { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("NominaResumen")]
    public virtual Empleado? CodigoEmpleadoNavigation { get; set; }

    [ForeignKey("CodigoNomina, CodigoSucursal")]
    [InverseProperty("NominaResumen")]
    public virtual Nomina Nomina { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroDetalleNomina", "CodigoNomina", "CodigoSucursal")]
[Index("CodigoTipoMovimientoNomina", Name = "IX_Relationship52")]
[Index("CodigoEmpleado", Name = "IX_Relationship54")]
public partial class DetalleNomina
{
    [Key]
    public int CodigoNomina { get; set; }

    [Key]
    public short NumeroDetalleNomina { get; set; }

    public short? CodigoTipoMovimientoNomina { get; set; }

    [Column(TypeName = "money")]
    public decimal Valor { get; set; }

    public int? CodigoEmpleado { get; set; }

    [Key]
    public int CodigoSucursal { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("DetalleNomina")]
    public virtual Empleado? CodigoEmpleadoNavigation { get; set; }

    [ForeignKey("CodigoTipoMovimientoNomina")]
    [InverseProperty("DetalleNomina")]
    public virtual TipoMovimientoNomina? CodigoTipoMovimientoNominaNavigation { get; set; }

    [ForeignKey("CodigoNomina, CodigoSucursal")]
    [InverseProperty("DetalleNomina")]
    public virtual Nomina Nomina { get; set; } = null!;
}

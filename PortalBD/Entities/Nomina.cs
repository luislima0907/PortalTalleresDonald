using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoNomina", "CodigoSucursal")]
public partial class Nomina
{
    [Key]
    public int CodigoSucursal { get; set; }

    [Key]
    public int CodigoNomina { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    public DateOnly Inicio { get; set; }

    public DateOnly Fin { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("Nomina")]
    public virtual Sucursal CodigoSucursalNavigation { get; set; } = null!;

    [InverseProperty("Nomina")]
    public virtual ICollection<DetalleNomina> DetalleNomina { get; set; } = new List<DetalleNomina>();

    [InverseProperty("Nomina")]
    public virtual ICollection<NominaResumen> NominaResumen { get; set; } = new List<NominaResumen>();
}

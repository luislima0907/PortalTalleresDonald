using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoTaller", Name = "IX_Relationship1")]
public partial class Sucursal
{
    [Key]
    public int CodigoSucursal { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string NombreSucursal { get; set; } = null!;

    public int CodigoTaller { get; set; }

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<Bodega> Bodega { get; set; } = new List<Bodega>();

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [ForeignKey("CodigoTaller")]
    [InverseProperty("Sucursal")]
    public virtual Taller CodigoTallerNavigation { get; set; } = null!;

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<Nomina> Nomina { get; set; } = new List<Nomina>();

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<Requisicion> Requisicion { get; set; } = new List<Requisicion>();

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<SucursalDireccion> SucursalDireccion { get; set; } = new List<SucursalDireccion>();

    [InverseProperty("CodigoSucursalNavigation")]
    public virtual ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
}

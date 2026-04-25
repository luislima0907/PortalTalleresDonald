using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class Taller
{
    [Key]
    public int CodigoTaller { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string RazonSocial { get; set; } = null!;

    [StringLength(60)]
    [Unicode(false)]
    public string NombreComercial { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? NIT { get; set; }

    [InverseProperty("CodigoTallerNavigation")]
    public virtual ICollection<ContratroTrabajo> ContratroTrabajo { get; set; } = new List<ContratroTrabajo>();

    [InverseProperty("CodigoTallerNavigation")]
    public virtual ICollection<Sucursal> Sucursal { get; set; } = new List<Sucursal>();

    [InverseProperty("CodigoTallerNavigation")]
    public virtual ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
}

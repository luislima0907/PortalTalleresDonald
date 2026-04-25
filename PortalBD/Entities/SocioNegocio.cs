using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoTipoSocioNegocio", Name = "IX_Relationship2")]
[Index("CodigoSocio", Name = "IX_SocioNegocio")]
public partial class SocioNegocio
{
    [Key]
    public int CodigoSocio { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PrimerNombre { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SegundoNombre { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PrimerApellido { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SegundoApellido { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? CUI { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? NIT { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? RazonSocial { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Genero { get; set; } = null!;

    public int? CodigoTipoSocioNegocio { get; set; }

    [InverseProperty("CodigoSocioNavigation")]
    public virtual ICollection<Cliente> Cliente { get; set; } = new List<Cliente>();

    [ForeignKey("CodigoTipoSocioNegocio")]
    [InverseProperty("SocioNegocio")]
    public virtual TipoSocioNegocio? CodigoTipoSocioNegocioNavigation { get; set; }

    [InverseProperty("CodigoSocioNavigation")]
    public virtual ICollection<Empleado> Empleado { get; set; } = new List<Empleado>();

    [InverseProperty("CodigoSocioNavigation")]
    public virtual ICollection<Proveedor> Proveedor { get; set; } = new List<Proveedor>();

    [InverseProperty("CodigoSocioNavigation")]
    public virtual ICollection<SocioNegocioTelefono> SocioNegocioTelefono { get; set; } = new List<SocioNegocioTelefono>();
}

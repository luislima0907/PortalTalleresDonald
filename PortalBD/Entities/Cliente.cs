using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoCliente", Name = "IX_Cliente")]
[Index("CodigoSocio", Name = "IX_Relationship3")]
public partial class Cliente
{
    [Key]
    public int CodigoCliente { get; set; }

    public int CodigoSocio { get; set; }

    [InverseProperty("CodigoClienteNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [ForeignKey("CodigoSocio")]
    [InverseProperty("Cliente")]
    public virtual SocioNegocio CodigoSocioNavigation { get; set; } = null!;

    [InverseProperty("CodigoClienteNavigation")]
    public virtual ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
}

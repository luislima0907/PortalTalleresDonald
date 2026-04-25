using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoLinea", "CodigoMarca")]
public partial class Linea
{
    [Key]
    public int CodigoMarca { get; set; }

    [Key]
    public int CodigoLinea { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("Linea")]
    public virtual ICollection<Automovil> Automovil { get; set; } = new List<Automovil>();

    [ForeignKey("CodigoMarca")]
    [InverseProperty("Linea")]
    public virtual Marca CodigoMarcaNavigation { get; set; } = null!;
}

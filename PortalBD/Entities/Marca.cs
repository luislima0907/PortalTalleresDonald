using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class Marca
{
    [Key]
    public int CodigoMarca { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("CodigoMarcaNavigation")]
    public virtual ICollection<Linea> Linea { get; set; } = new List<Linea>();
}

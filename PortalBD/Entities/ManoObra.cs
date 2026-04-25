using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class ManoObra
{
    [Key]
    public int CodigoManoObra { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "money")]
    public decimal? Precio { get; set; }

    [InverseProperty("CodigoManoObraNavigation")]
    public virtual ICollection<DetalleManoDeObra> DetalleManoDeObra { get; set; } = new List<DetalleManoDeObra>();
}

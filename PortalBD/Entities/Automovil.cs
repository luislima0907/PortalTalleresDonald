using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[Index("CodigoMarca", "CodigoLinea", Name = "IX_Automovil_MarcaLinea")]
[Index("Placa", Name = "IX_Automovil_Placa")]
[Index("CodigoLinea", "CodigoMarca", Name = "IX_Relationship5")]
public partial class Automovil
{
    [Key]
    public int CodigoAutomovil { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? Placa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; } = null!;

    [StringLength(60)]
    [Unicode(false)]
    public string VIN { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? Motor { get; set; }

    public int Modelo { get; set; }

    public int? CodigoLinea { get; set; }

    public int? CodigoMarca { get; set; }

    [InverseProperty("CodigoAutomovilNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [ForeignKey("CodigoLinea, CodigoMarca")]
    [InverseProperty("Automovil")]
    public virtual Linea? Linea { get; set; }
}

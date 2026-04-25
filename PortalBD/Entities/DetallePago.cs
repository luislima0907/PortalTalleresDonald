using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("Serie", "Numero", "CodigoTipoDocumentoFiscal", "NumeroPago")]
[Index("CodigoTipoPago", Name = "IX_Relationship32")]
public partial class DetallePago
{
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string Serie { get; set; } = null!;

    [Key]
    public int Numero { get; set; }

    [Key]
    public int CodigoTipoDocumentoFiscal { get; set; }

    [Key]
    public int NumeroPago { get; set; }

    [Column(TypeName = "money")]
    public decimal? Valor { get; set; }

    public int? CodigoTipoPago { get; set; }

    [ForeignKey("CodigoTipoPago")]
    [InverseProperty("DetallePago")]
    public virtual TipoPago? CodigoTipoPagoNavigation { get; set; }

    [ForeignKey("Serie, Numero, CodigoTipoDocumentoFiscal")]
    [InverseProperty("DetallePago")]
    public virtual DocumentoFiscal DocumentoFiscal { get; set; } = null!;
}

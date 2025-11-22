using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("companyshowcase")]
[Index("Companyid", Name = "unique_company_showcase", IsUnique = true)]
public partial class Companyshowcase
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("companyid")]
    public int? Companyid { get; set; }

    [Column("showcasetext")]
    public string? Showcasetext { get; set; }

    [Column("buttontext")]
    [StringLength(100)]
    public string? Buttontext { get; set; }

    [Column("buttonurl")]
    [StringLength(500)]
    public string? Buttonurl { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [ForeignKey("Companyid")]
    [InverseProperty("Companyshowcase")]
    public virtual Company? Company { get; set; }

    [InverseProperty("Showcase")]
    public virtual ICollection<Showcaseproduct> Showcaseproducts { get; set; } = new List<Showcaseproduct>();
}

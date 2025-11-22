using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productimage")]
public partial class Productimage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("imageurl")]
    [StringLength(500)]
    public string Imageurl { get; set; } = null!;

    [Column("imagename")]
    [StringLength(200)]
    public string? Imagename { get; set; }

    [Column("imagesize")]
    public int? Imagesize { get; set; }

    [Column("imageorder")]
    public int? Imageorder { get; set; }

    [Column("isprimary")]
    public bool? Isprimary { get; set; }

    [Column("alttextturkish")]
    [StringLength(200)]
    public string? Alttextturkish { get; set; }

    [Column("alttextenglish")]
    [StringLength(200)]
    public string? Alttextenglish { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Productimages")]
    public virtual Product? Product { get; set; }
}

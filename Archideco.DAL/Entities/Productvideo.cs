using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productvideo")]
public partial class Productvideo
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("videourl")]
    [StringLength(500)]
    public string Videourl { get; set; } = null!;

    [Column("videoname")]
    [StringLength(200)]
    public string? Videoname { get; set; }

    [Column("videosize")]
    public int? Videosize { get; set; }

    [Column("videoduration")]
    public int? Videoduration { get; set; }

    [Column("videoorder")]
    public int? Videoorder { get; set; }

    [Column("thumbnailurl")]
    [StringLength(500)]
    public string? Thumbnailurl { get; set; }

    [Column("titleturkish")]
    [StringLength(200)]
    public string? Titleturkish { get; set; }

    [Column("titleenglish")]
    [StringLength(200)]
    public string? Titleenglish { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Productvideos")]
    public virtual Product? Product { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("articleimage")]
public partial class Articleimage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("articleid")]
    public int Articleid { get; set; }

    [Column("imageurl")]
    public string Imageurl { get; set; } = null!;

    [Column("imagetype")]
    [StringLength(50)]
    public string? Imagetype { get; set; }

    [Column("alttext")]
    [StringLength(255)]
    public string? Alttext { get; set; }

    [Column("displayorder")]
    public int? Displayorder { get; set; }

    [ForeignKey("Articleid")]
    [InverseProperty("Articleimages")]
    public virtual Article Article { get; set; } = null!;
}

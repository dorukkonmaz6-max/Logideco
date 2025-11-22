using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("article")]
public partial class Article
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    [StringLength(255)]
    public string Title { get; set; } = null!;

    [Column("category")]
    [StringLength(100)]
    public string Category { get; set; } = null!;

    [Column("thumbnailurl")]
    public string? Thumbnailurl { get; set; }

    [Column("imageurl")]
    public string? Imageurl { get; set; }

    [Column("content")]
    public string Content { get; set; } = null!;

    [Column("publishdate", TypeName = "timestamp without time zone")]
    public DateTime? Publishdate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("authorname")]
    [StringLength(100)]
    public string? Authorname { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("readtime")]
    public int? Readtime { get; set; }

    [InverseProperty("Article")]
    public virtual ICollection<Articleimage> Articleimages { get; set; } = new List<Articleimage>();
}

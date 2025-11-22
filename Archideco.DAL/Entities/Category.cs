using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("category")]
public partial class Category
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nameturkish")]
    [StringLength(100)]
    public string? Nameturkish { get; set; }

    [Column("nameenglish")]
    [StringLength(100)]
    public string? Nameenglish { get; set; }

    [Column("parentcategoryid")]
    public int? Parentcategoryid { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("categoryimageurl")]
    [StringLength(500)]
    public string? Categoryimageurl { get; set; }

    [Column("maincategoryid")]
    public int? Maincategoryid { get; set; }

    [InverseProperty("Parentcategory")]
    public virtual ICollection<Category> InverseParentcategory { get; set; } = new List<Category>();

    [ForeignKey("Parentcategoryid")]
    [InverseProperty("InverseParentcategory")]
    public virtual Category? Parentcategory { get; set; }
}

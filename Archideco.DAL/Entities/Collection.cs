using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("collection")]
public partial class Collection
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("brandid")]
    public int? Brandid { get; set; }

    [Column("collectionname")]
    [StringLength(100)]
    public string Collectionname { get; set; } = null!;

    [Column("collectioncode")]
    [StringLength(50)]
    public string? Collectioncode { get; set; }

    [Column("season")]
    [StringLength(50)]
    public string? Season { get; set; }

    [Column("year")]
    public int? Year { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Brandid")]
    [InverseProperty("Collections")]
    public virtual Brand? Brand { get; set; }

    [InverseProperty("Collection")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

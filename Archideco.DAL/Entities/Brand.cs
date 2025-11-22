using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("brand")]
public partial class Brand
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("brandname")]
    [StringLength(100)]
    public string Brandname { get; set; } = null!;

    [Column("brandcode")]
    [StringLength(50)]
    public string? Brandcode { get; set; }

    [Column("logourl")]
    [StringLength(500)]
    public string? Logourl { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [InverseProperty("Brand")]
    public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();

    [InverseProperty("Brand")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

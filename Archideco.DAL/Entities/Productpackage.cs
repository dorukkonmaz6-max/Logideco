using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productpackage")]
[Index("Displayorder", "Isactive", Name = "idx_product_packages_order")]
public partial class Productpackage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("packagename")]
    [StringLength(255)]
    public string Packagename { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("buttontext")]
    [StringLength(100)]
    public string? Buttontext { get; set; }

    [Column("displayorder")]
    public int Displayorder { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("buttonurl")]
    [StringLength(500)]
    public string? Buttonurl { get; set; }

    [InverseProperty("Package")]
    public virtual ICollection<Packageproduct> Packageproducts { get; set; } = new List<Packageproduct>();
}

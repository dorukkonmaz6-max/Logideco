using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("featuredproductsfurniture")]
[Index("Productid", Name = "unique_featured_furniture", IsUnique = true)]
public partial class Featuredproductsfurniture
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("displayorder")]
    public int Displayorder { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Featuredproductsfurniture")]
    public virtual Product? Product { get; set; }
}

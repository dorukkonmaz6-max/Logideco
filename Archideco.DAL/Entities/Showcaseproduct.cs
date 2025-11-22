using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("showcaseproduct")]
[Index("Showcaseid", "Displayorder", Name = "idx_showcase_products_order")]
[Index("Showcaseid", "Productid", Name = "unique_showcase_product", IsUnique = true)]
public partial class Showcaseproduct
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("showcaseid")]
    public int? Showcaseid { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("displayorder")]
    public int Displayorder { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Showcaseproducts")]
    public virtual Product? Product { get; set; }

    [ForeignKey("Showcaseid")]
    [InverseProperty("Showcaseproducts")]
    public virtual Companyshowcase? Showcase { get; set; }
}

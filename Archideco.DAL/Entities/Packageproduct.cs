using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("packageproduct")]
[Index("Packageid", Name = "idx_package_products_package")]
[Index("Productid", Name = "idx_package_products_product")]
[Index("Packageid", "Productid", Name = "unique_package_product", IsUnique = true)]
public partial class Packageproduct
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("packageid")]
    public int? Packageid { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [ForeignKey("Packageid")]
    [InverseProperty("Packageproducts")]
    public virtual Productpackage? Package { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Packageproducts")]
    public virtual Product? Product { get; set; }
}

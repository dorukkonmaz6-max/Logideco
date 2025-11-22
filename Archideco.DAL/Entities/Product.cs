using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("product")]
[Index("Productcode", Name = "products_productcode_key", IsUnique = true)]
public partial class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("companyid")]
    public int? Companyid { get; set; }

    [Column("brandid")]
    public int? Brandid { get; set; }

    [Column("collectionid")]
    public int? Collectionid { get; set; }

    [Column("productcode")]
    [StringLength(50)]
    public string Productcode { get; set; } = null!;

    [Column("nameturkish")]
    [StringLength(200)]
    public string Nameturkish { get; set; } = null!;

    [Column("nameenglish")]
    [StringLength(200)]
    public string Nameenglish { get; set; } = null!;

    [Column("descriptionturkish")]
    public string? Descriptionturkish { get; set; }

    [Column("descriptionenglish")]
    public string? Descriptionenglish { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("minorder")]
    public int? Minorder { get; set; }

    [Column("deliverytime")]
    public int? Deliverytime { get; set; }

    [Column("isfeatured")]
    public bool? Isfeatured { get; set; }

    [ForeignKey("Brandid")]
    [InverseProperty("Products")]
    public virtual Brand? Brand { get; set; }

    [ForeignKey("Collectionid")]
    [InverseProperty("Products")]
    public virtual Collection? Collection { get; set; }

    [ForeignKey("Companyid")]
    [InverseProperty("Products")]
    public virtual Company? Company { get; set; }

    [InverseProperty("Product")]
    public virtual Featuredproductsdecoration? Featuredproductsdecoration { get; set; }

    [InverseProperty("Product")]
    public virtual Featuredproductsfurniture? Featuredproductsfurniture { get; set; }

    [InverseProperty("Product")]
    public virtual Featuredproductslighting? Featuredproductslighting { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<Packageproduct> Packageproducts { get; set; } = new List<Packageproduct>();

    [InverseProperty("Product")]
    public virtual ICollection<Productdocument> Productdocuments { get; set; } = new List<Productdocument>();

    [InverseProperty("Product")]
    public virtual ICollection<Productimage> Productimages { get; set; } = new List<Productimage>();

    [InverseProperty("Product")]
    public virtual ICollection<Productproperty> Productproperties { get; set; } = new List<Productproperty>();

    [InverseProperty("Product")]
    public virtual ICollection<Productvideo> Productvideos { get; set; } = new List<Productvideo>();

    [InverseProperty("Product")]
    public virtual ICollection<Showcaseproduct> Showcaseproducts { get; set; } = new List<Showcaseproduct>();
}

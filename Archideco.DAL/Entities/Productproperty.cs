using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productproperty")]
public partial class Productproperty
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("propertynameturkish")]
    [StringLength(100)]
    public string Propertynameturkish { get; set; } = null!;

    [Column("propertynameenglish")]
    [StringLength(100)]
    public string? Propertynameenglish { get; set; }

    [Column("propertyvalueturkish")]
    [StringLength(200)]
    public string Propertyvalueturkish { get; set; } = null!;

    [Column("propertyvalueenglish")]
    [StringLength(200)]
    public string? Propertyvalueenglish { get; set; }

    [Column("propertyorder")]
    public int? Propertyorder { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Productproperties")]
    public virtual Product? Product { get; set; }
}

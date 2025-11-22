using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productdocument")]
public partial class Productdocument
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productid")]
    public int? Productid { get; set; }

    [Column("documenturl")]
    [StringLength(500)]
    public string Documenturl { get; set; } = null!;

    [Column("documentname")]
    [StringLength(200)]
    public string Documentname { get; set; } = null!;

    [Column("documenttype")]
    [StringLength(50)]
    public string? Documenttype { get; set; }

    [Column("documentsize")]
    public int? Documentsize { get; set; }

    [Column("documentorder")]
    public int? Documentorder { get; set; }

    [Column("titleturkish")]
    [StringLength(200)]
    public string? Titleturkish { get; set; }

    [Column("titleenglish")]
    [StringLength(200)]
    public string? Titleenglish { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("Productdocuments")]
    public virtual Product? Product { get; set; }
}

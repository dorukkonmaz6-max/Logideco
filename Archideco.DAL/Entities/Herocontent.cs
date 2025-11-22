using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("herocontent")]
public partial class Herocontent
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("maintitle")]
    [StringLength(200)]
    public string Maintitle { get; set; } = null!;

    [Column("buttontext")]
    [StringLength(50)]
    public string Buttontext { get; set; } = null!;

    [Column("buttonurl")]
    [StringLength(500)]
    public string? Buttonurl { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("updatedby")]
    [StringLength(100)]
    public string? Updatedby { get; set; }
}

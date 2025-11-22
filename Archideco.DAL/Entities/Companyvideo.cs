using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("companyvideo")]
public partial class Companyvideo
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("companyid")]
    public int Companyid { get; set; }

    [Column("title")]
    [StringLength(255)]
    public string Title { get; set; } = null!;

    [Column("videourl")]
    [StringLength(500)]
    public string? Videourl { get; set; }

    [Column("thumbnailurl")]
    [StringLength(500)]
    public string? Thumbnailurl { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("aboutus")]
public partial class Aboutus
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("imageurl")]
    [StringLength(500)]
    public string? Imageurl { get; set; }

    [Column("contentturkish")]
    public string? Contentturkish { get; set; }

    [Column("contentenglish")]
    public string? Contentenglish { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }
}

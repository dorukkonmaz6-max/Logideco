using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("homeslider")]
public partial class Homeslider
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("titleturkish")]
    [StringLength(255)]
    public string? Titleturkish { get; set; }

    [Column("titleenglish")]
    [StringLength(255)]
    public string? Titleenglish { get; set; }

    [Column("descriptionturkish")]
    public string? Descriptionturkish { get; set; }

    [Column("descriptionenglish")]
    public string? Descriptionenglish { get; set; }

    [Column("buttontextturkish")]
    [StringLength(100)]
    public string? Buttontextturkish { get; set; }

    [Column("buttontextenglish")]
    [StringLength(100)]
    public string? Buttontextenglish { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("imageurl")]
    [StringLength(500)]
    public string? Imageurl { get; set; }

    [Column("buttonurl")]
    public string? Buttonurl { get; set; }
}

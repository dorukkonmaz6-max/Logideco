using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("faq")]
public partial class Faq
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("questionturkish")]
    [StringLength(500)]
    public string? Questionturkish { get; set; }

    [Column("questionenglish")]
    [StringLength(500)]
    public string? Questionenglish { get; set; }

    [Column("answerturkish")]
    public string? Answerturkish { get; set; }

    [Column("answerenglish")]
    public string? Answerenglish { get; set; }

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime? Createddate { get; set; }

    [Column("updateddate", TypeName = "timestamp without time zone")]
    public DateTime? Updateddate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }
}

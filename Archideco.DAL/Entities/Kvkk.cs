using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("KVKK")]
public partial class Kvkk
{
    [Key]
    public int Id { get; set; }

    public string? Title { get; set; }

    [Column("Text ")]
    public string? Text { get; set; }
}

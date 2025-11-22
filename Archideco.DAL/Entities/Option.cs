using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("option")]
public partial class Option
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("optiongroupid")]
    public int Optiongroupid { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [ForeignKey("Optiongroupid")]
    [InverseProperty("Options")]
    public virtual Optiongroup Optiongroup { get; set; } = null!;
}

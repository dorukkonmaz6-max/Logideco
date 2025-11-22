using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("district")]
public partial class District
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("cityid")]
    public int Cityid { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [ForeignKey("Cityid")]
    [InverseProperty("Districts")]
    public virtual City City { get; set; } = null!;

    [InverseProperty("District")]
    public virtual ICollection<Company> Companies { get; set; } = new List<Company>();
}

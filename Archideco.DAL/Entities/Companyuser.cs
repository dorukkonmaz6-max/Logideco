using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("companyuser")]
public partial class Companyuser
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("companyid")]
    public int? Companyid { get; set; }

    [Column("firstname")]
    [StringLength(100)]
    public string? Firstname { get; set; }

    [Column("lastname")]
    [StringLength(100)]
    public string? Lastname { get; set; }

    [Column("email")]
    [StringLength(255)]
    public string? Email { get; set; }

    [Column("password")]
    [StringLength(255)]
    public string? Password { get; set; }

    [Column("role")]
    [StringLength(50)]
    public string? Role { get; set; }

    [Column("iscompanyadmin")]
    public bool? Iscompanyadmin { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [ForeignKey("Companyid")]
    [InverseProperty("Companyusers")]
    public virtual Company? Company { get; set; }
}

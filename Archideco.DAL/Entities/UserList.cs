using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("UserList")]
public partial class UserList
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? ListName { get; set; }

    public TimeOnly? CreatedDate { get; set; }
}

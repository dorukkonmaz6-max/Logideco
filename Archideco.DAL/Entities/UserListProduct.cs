using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("UserListProduct")]
public partial class UserListProduct
{
    [Key]
    public int Id { get; set; }

    public int? UserListId { get; set; }

    public int? ProductId { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? AddedDate { get; set; }
}

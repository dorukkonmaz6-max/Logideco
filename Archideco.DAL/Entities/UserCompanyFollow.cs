using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("UserCompanyFollow")]
public partial class UserCompanyFollow
{
    [Key]
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? CompanyId { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? FollowDate { get; set; }
}

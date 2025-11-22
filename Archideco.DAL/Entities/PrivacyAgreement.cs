using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("Privacy Agreement")]
public partial class PrivacyAgreement
{
    [Key]
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Text { get; set; }
}

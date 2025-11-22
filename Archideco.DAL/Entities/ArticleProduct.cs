using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("ArticleProduct")]
public partial class ArticleProduct
{
    [Key]
    public int Id { get; set; }

    public int? ArticleId { get; set; }

    public int? ProductId { get; set; }

    public bool? IsActive { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? CreatedDate { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? UpdateDate { get; set; }

    public string? ButtonUrl { get; set; }

    public string? ButtonName { get; set; }
}

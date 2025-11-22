using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("Message")]
public partial class Message
{
    [Key]
    public long Id { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public string Content { get; set; } = null!;

    [Column(TypeName = "timestamp without time zone")]
    public DateTime SendDate { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? ReadDate { get; set; }

    public int? ProductId { get; set; }
}

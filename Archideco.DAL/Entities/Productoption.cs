using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("productoption")]
public partial class Productoption
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("productId")]
    public int ProductId { get; set; }

    [Column("optionId")]
    public int OptionId { get; set; }

    [Column("stock")]
    public int Stock { get; set; }

    [Column("price", TypeName = "money")]
    public decimal Price { get; set; }
}

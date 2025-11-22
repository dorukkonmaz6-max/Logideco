using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("HomePageCategorySetting")]
public partial class HomePageCategorySetting
{
    [Key]
    public int Id { get; set; }

    public int? DisplayOrder { get; set; }

    public int? MainCategoryId { get; set; }
}

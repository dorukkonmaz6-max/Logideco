using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Entities;

[Table("company")]
public partial class Company
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("companyname")]
    [StringLength(255)]
    public string? Companyname { get; set; }

    [Column("website")]
    [StringLength(255)]
    public string? Website { get; set; }

    [Column("districtid")]
    public int? Districtid { get; set; }

    [Column("professiongroup")]
    [StringLength(100)]
    public string? Professiongroup { get; set; }

    [Column("taxnumber")]
    [StringLength(50)]
    public string? Taxnumber { get; set; }

    [Column("tradetitle")]
    [StringLength(255)]
    public string? Tradetitle { get; set; }

    [Column("descriptionturkish")]
    public string? Descriptionturkish { get; set; }

    [Column("descriptionenglish")]
    public string? Descriptionenglish { get; set; }

    [Column("registrationdate", TypeName = "timestamp without time zone")]
    public DateTime? Registrationdate { get; set; }

    [Column("isactive")]
    public bool? Isactive { get; set; }

    [Column("featuredorder")]
    public int? Featuredorder { get; set; }

    [Column("companyauthorized")]
    public string? Companyauthorized { get; set; }

    [Column("origin")]
    public string? Origin { get; set; }

    [Column("phone", TypeName = "character varying")]
    public string? Phone { get; set; }

    [Column("fax", TypeName = "character varying")]
    public string? Fax { get; set; }

    [Column("adress")]
    public string? Adress { get; set; }

    [Column("twitter")]
    public string? Twitter { get; set; }

    [Column("instagram")]
    public string? Instagram { get; set; }

    [Column("facebook")]
    public string? Facebook { get; set; }

    [Column("youtube")]
    public string? Youtube { get; set; }

    [Column(" linkedIn")]
    public string? LinkedIn { get; set; }

    [Column("logourl")]
    public string? Logourl { get; set; }

    [Column("coverimgurl")]
    public string? Coverimgurl { get; set; }

    [InverseProperty("Company")]
    public virtual Companyshowcase? Companyshowcase { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<Companyuser> Companyusers { get; set; } = new List<Companyuser>();

    [ForeignKey("Districtid")]
    [InverseProperty("Companies")]
    public virtual District? District { get; set; }

    [InverseProperty("Company")]
    public virtual Featuredcompany? Featuredcompany { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

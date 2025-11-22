using System;
using System.Collections.Generic;
using Archideco.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Context;

public partial class ArchidecoDbContext : DbContext
{
    public ArchidecoDbContext()
    {
    }

    public ArchidecoDbContext(DbContextOptions<ArchidecoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aboutu> Aboutus { get; set; }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<ArticleProduct> ArticleProducts { get; set; }

    public virtual DbSet<Articleimage> Articleimages { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Cmsuser> Cmsusers { get; set; }

    public virtual DbSet<Collection> Collections { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Companyarticle> Companyarticles { get; set; }

    public virtual DbSet<Companycatalog> Companycatalogs { get; set; }

    public virtual DbSet<Companyshowcase> Companyshowcases { get; set; }

    public virtual DbSet<Companyuser> Companyusers { get; set; }

    public virtual DbSet<Companyvideo> Companyvideos { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Faq> Faqs { get; set; }

    public virtual DbSet<Featuredcompany> Featuredcompanies { get; set; }

    public virtual DbSet<Featuredproductsdecoration> Featuredproductsdecorations { get; set; }

    public virtual DbSet<Featuredproductsfurniture> Featuredproductsfurnitures { get; set; }

    public virtual DbSet<Featuredproductslighting> Featuredproductslightings { get; set; }

    public virtual DbSet<Herocontent> Herocontents { get; set; }

    public virtual DbSet<HomePageCategorySetting> HomePageCategorySettings { get; set; }

    public virtual DbSet<Homeslider> Homesliders { get; set; }

    public virtual DbSet<Kvkk> Kvkks { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Option> Options { get; set; }

    public virtual DbSet<Optiongroup> Optiongroups { get; set; }

    public virtual DbSet<Packageproduct> Packageproducts { get; set; }

    public virtual DbSet<PrivacyAgreement> PrivacyAgreements { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Productcategory> Productcategories { get; set; }

    public virtual DbSet<Productdocument> Productdocuments { get; set; }

    public virtual DbSet<Productimage> Productimages { get; set; }

    public virtual DbSet<Productoption> Productoptions { get; set; }

    public virtual DbSet<Productpackage> Productpackages { get; set; }

    public virtual DbSet<Productproperty> Productproperties { get; set; }

    public virtual DbSet<Productvideo> Productvideos { get; set; }

    public virtual DbSet<Showcaseproduct> Showcaseproducts { get; set; }

    public virtual DbSet<Siteuser> Siteusers { get; set; }

    public virtual DbSet<UserCompanyFollow> UserCompanyFollows { get; set; }

    public virtual DbSet<UserList> UserLists { get; set; }

    public virtual DbSet<UserListProduct> UserListProducts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=178.18.196.10;Database=Logideco;Username=postgres;Password=WF*6_N6y3+mw*5");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aboutu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("aboutus_pkey");

            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("articles_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('articles_id_seq'::regclass)");
            entity.Property(e => e.Isactive).HasDefaultValue(false);
            entity.Property(e => e.Publishdate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<ArticleProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ArticleProduct_pkey");
        });

        modelBuilder.Entity<Articleimage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("articleimages_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('articleimages_id_seq'::regclass)");

            entity.HasOne(d => d.Article).WithMany(p => p.Articleimages).HasConstraintName("articleimages_articleid_fkey");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("brands_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('brands_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productcategories_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Maincategoryid).HasDefaultValue(0);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Parentcategory).WithMany(p => p.InverseParentcategory).HasConstraintName("productcategories_parentcategoryid_fkey");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cities_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('cities_id_seq'::regclass)");

            entity.HasOne(d => d.Country).WithMany(p => p.Cities).HasConstraintName("cities_countryid_fkey");
        });

        modelBuilder.Entity<Cmsuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cmsusers_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('cmsusers_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("collections_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('collections_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Brand).WithMany(p => p.Collections).HasConstraintName("collections_brandid_fkey");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companies_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('companies_id_seq'::regclass)");
            entity.Property(e => e.Featuredorder).HasDefaultValueSql("'-1'::integer");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Registrationdate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.District).WithMany(p => p.Companies).HasConstraintName("companies_districtid_fkey");
        });

        modelBuilder.Entity<Companyarticle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companyarticle_pkey");

            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Companycatalog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companycatalog_pkey");

            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Companyshowcase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companyshowcase_pkey");

            entity.Property(e => e.Buttontext).HasDefaultValueSql("'Mesaj At'::character varying");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Company).WithOne(p => p.Companyshowcase).HasConstraintName("companyshowcase_companyid_fkey");
        });

        modelBuilder.Entity<Companyuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companyusers_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('companyusers_id_seq'::regclass)");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Iscompanyadmin).HasDefaultValue(false);

            entity.HasOne(d => d.Company).WithMany(p => p.Companyusers).HasConstraintName("companyusers_companyid_fkey");
        });

        modelBuilder.Entity<Companyvideo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companyvideo_pkey");

            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("countries_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('countries_id_seq'::regclass)");
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("districts_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('districts_id_seq'::regclass)");

            entity.HasOne(d => d.City).WithMany(p => p.Districts).HasConstraintName("districts_cityid_fkey");
        });

        modelBuilder.Entity<Faq>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("faq_pkey");

            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Featuredcompany>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featuredcompanies_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('featuredcompanies_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Company).WithOne(p => p.Featuredcompany).HasConstraintName("featuredcompanies_companyid_fkey");
        });

        modelBuilder.Entity<Featuredproductsdecoration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featuredproductsdecoration1_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('featuredproductsdecoration1_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Product).WithOne(p => p.Featuredproductsdecoration)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("featuredproductsdecoration1_productid_fkey");
        });

        modelBuilder.Entity<Featuredproductsfurniture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featuredproductsfurniture_pkey");

            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Product).WithOne(p => p.Featuredproductsfurniture)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("featuredproductsfurniture_productid_fkey");
        });

        modelBuilder.Entity<Featuredproductslighting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featuredproductslighting_pkey");

            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Product).WithOne(p => p.Featuredproductslighting)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("featuredproductslighting_productid_fkey");
        });

        modelBuilder.Entity<Herocontent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("herocontent_pkey");

            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<HomePageCategorySetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("HomePageCategorySetting_pkey");
        });

        modelBuilder.Entity<Homeslider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("homeslider_pkey");

            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Kvkk>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("KVKK_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('\"KVKK_id_seq\"'::regclass)");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Message_pkey");
        });

        modelBuilder.Entity<Option>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("option_pkey");

            entity.HasOne(d => d.Optiongroup).WithMany(p => p.Options).HasConstraintName("option_optiongroupid_fkey");
        });

        modelBuilder.Entity<Optiongroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("optiongroup_pkey");
        });

        modelBuilder.Entity<Packageproduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("packageproducts_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('packageproducts_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Package).WithMany(p => p.Packageproducts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("packageproducts_packageid_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.Packageproducts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("packageproducts_productid_fkey");
        });

        modelBuilder.Entity<PrivacyAgreement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Privacy Agreement_pkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('products_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Isfeatured).HasDefaultValue(false);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Brand).WithMany(p => p.Products).HasConstraintName("products_brandid_fkey");

            entity.HasOne(d => d.Collection).WithMany(p => p.Products).HasConstraintName("products_collectionid_fkey");

            entity.HasOne(d => d.Company).WithMany(p => p.Products).HasConstraintName("products_companyid_fkey");
        });

        modelBuilder.Entity<Productcategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productcategory_pkey");
        });

        modelBuilder.Entity<Productdocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productdocuments_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productdocuments_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Documentorder).HasDefaultValue(0);
            entity.Property(e => e.Isactive).HasDefaultValue(true);

            entity.HasOne(d => d.Product).WithMany(p => p.Productdocuments).HasConstraintName("productdocuments_productid_fkey");
        });

        modelBuilder.Entity<Productimage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productimages_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productimages_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Imageorder).HasDefaultValue(0);
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Isprimary).HasDefaultValue(false);

            entity.HasOne(d => d.Product).WithMany(p => p.Productimages).HasConstraintName("productimages_productid_fkey");
        });

        modelBuilder.Entity<Productoption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productoption_pkey");
        });

        modelBuilder.Entity<Productpackage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productpackages_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productpackages_id_seq'::regclass)");
            entity.Property(e => e.Buttontext).HasDefaultValueSql("'Ürünleri İncele'::character varying");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Updateddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Productproperty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productproperties_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productproperties_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Propertyorder).HasDefaultValue(0);

            entity.HasOne(d => d.Product).WithMany(p => p.Productproperties).HasConstraintName("productproperties_productid_fkey");
        });

        modelBuilder.Entity<Productvideo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("productvideos_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('productvideos_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
            entity.Property(e => e.Videoorder).HasDefaultValue(0);

            entity.HasOne(d => d.Product).WithMany(p => p.Productvideos).HasConstraintName("productvideos_productid_fkey");
        });

        modelBuilder.Entity<Showcaseproduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("showcaseproducts_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('showcaseproducts_id_seq'::regclass)");
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Product).WithMany(p => p.Showcaseproducts).HasConstraintName("showcaseproducts_productid_fkey");

            entity.HasOne(d => d.Showcase).WithMany(p => p.Showcaseproducts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("showcaseproducts_showcaseid_fkey");
        });

        modelBuilder.Entity<Siteuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("siteusers_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('siteusers_id_seq'::regclass)");
            entity.Property(e => e.Acceptedprivacypolicy).HasDefaultValue(false);
            entity.Property(e => e.Accepteduseragreement).HasDefaultValue(false);
            entity.Property(e => e.Createddate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Isactive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserCompanyFollow>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("UserCompanyFollow_pkey");
        });

        modelBuilder.Entity<UserList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("UserList_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('\"UserList_Id_seq\"'::regclass)");
        });

        modelBuilder.Entity<UserListProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("UserListProduct_pkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using Archideco.DAL.Entities;

public class ProductDetailViewModel
{
    public Product Product { get; set; }

    public List<Productimage> ProductImages { get; set; }

    public List<Productdocument> ProductDocuments { get; set; }

    public List<Productproperty> ProductProperties { get; set; }

    public List<Productvideo> ProductVideos { get; set; }

    public Company Companys { get; set; }

    public int MinOrder { get; set; }
    
    public int DeliveryTime { get; set; }

}

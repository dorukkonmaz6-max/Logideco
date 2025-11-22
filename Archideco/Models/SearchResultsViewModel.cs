using Archideco.DAL.Entities;

public class SearchResultsViewModel
{
    public string Query { get; set; }
    public List<Product> Products { get; set; }
    public List<Company> Companies { get; set; }
    public List<Article> Articles { get; set; }
}


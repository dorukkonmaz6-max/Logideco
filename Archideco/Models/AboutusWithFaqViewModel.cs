using Archideco.DAL.Entities;

namespace Archideco.Models;
public class AboutusWithFaqViewModel
{
    public Aboutus Aboutus { get; set; }
    public List<Faq> Faqs { get; set; }
}

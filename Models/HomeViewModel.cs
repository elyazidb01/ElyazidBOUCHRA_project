namespace ElyazidBOUCHRA_MVC.Models;

public class HomeViewModel
{
    public List<string> Categories { get; set; } = new();
    public List<ProductViewModel> Featured { get; set; } = new();
}
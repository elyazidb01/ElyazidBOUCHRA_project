namespace ElyazidBOUCHRA_MVC.Models;

public class CartItemViewModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public string Thumbnail { get; set; } = "";
    public int Quantity { get; set; }
    public decimal SubTotal => Price * Quantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.SubTotal);
}
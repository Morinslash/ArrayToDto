namespace ArrayMapper;

public class Product
{
    public string Sku 
    { 
        get => _sku;
        set => _sku = value?.Length >= 3 
            ? value.ToUpper() 
            : throw new ArgumentException("SKU must be 3+ characters");
    }
    private string _sku;
    public decimal Price 
    { 
        get => _price;
        set => _price = value > 0 
            ? value    
            : throw new ArgumentException("Price must be positive"); }
    private decimal _price;

    public string Category { get; set; }
    public int StockQuantity { get; set; }
}
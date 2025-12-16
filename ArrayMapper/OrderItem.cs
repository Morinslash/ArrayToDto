namespace ArrayMapper;

public class OrderItem
{
    public int Quantity 
    { 
        get => _quantity;
        set => _quantity = (value > 0 && value <= 1000) 
            ? value 
            : throw new ArgumentException("Quantity must be 1-1000");
    }
    private int _quantity;

    public string ProductCode { get; set; }
    public decimal UnitPrice { get; set; }
    public string Status { get; set; }
}
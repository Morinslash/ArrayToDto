namespace ArrayMapper;

public class UserProfile
{
    public string Name 
    { 
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value) 
            ? value.Trim().ToUpper() 
            : throw new ArgumentException("Name cannot be empty");
    }
    private string _name;

    public int Age 
    { 
        get => _age;
        set => _age = (value >= 18 && value <= 120) 
            ? value 
            : throw new ArgumentException("Age must be 18-120");
    }
    private int _age;

    public string Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
// Expected array length: 5

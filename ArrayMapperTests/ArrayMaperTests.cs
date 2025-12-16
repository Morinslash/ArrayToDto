using ArrayMapper;
using System.Reflection;

namespace ArrayMapperTests;

public class ArrayMapperTests
{
    [Fact]
    public void Map_ValidOrderItemArray_CreatesOrderItem()
    {
        // Arrange
        string[] values = ["5", "ABC123", "10.99", "Pending"];

        // Act
        var orderItem = ArrayMapperImplementation.Map<OrderItem>(values);

        // Assert
        Assert.Equal(5, orderItem.Quantity);
        Assert.Equal("ABC123", orderItem.ProductCode);
        Assert.Equal(10.99m, orderItem.UnitPrice);
        Assert.Equal("Pending", orderItem.Status);
    }

    [Fact]
    public void Map_ValidProductArray_CreatesProduct()
    {
        // Arrange
        string[] values = ["ABC123", "99.99", "Electronics", "50"];

        // Act
        var product = ArrayMapperImplementation.Map<Product>(values);

        // Assert
        Assert.Equal("ABC123", product.Sku);
        Assert.Equal(99.99m, product.Price);
        Assert.Equal("Electronics", product.Category);
        Assert.Equal(50, product.StockQuantity);
    }

    [Fact]
    public void Map_ValidUserProfileArray_CreatesUserProfile()
    {
        // Arrange
        string[] values = ["John Doe", "30", "john@example.com", "true", "2023-01-01"];

        // Act
        var userProfile = ArrayMapperImplementation.Map<UserProfile>(values);

        // Assert
        Assert.Equal("JOHN DOE", userProfile.Name);
        Assert.Equal(30, userProfile.Age);
        Assert.Equal("john@example.com", userProfile.Email);
        Assert.True(userProfile.IsActive);
        Assert.Equal(new DateTime(2023, 1, 1), userProfile.CreatedDate);
    }


    [Fact]
    public void Map_OrderItemWithInvalidQuantity_ThrowsArgumentException()
    {
        // Arrange
        string[] values = ["0", "ABC123", "10.99", "Pending"];

        // Act & Assert
        var ex = Assert.Throws<TargetInvocationException>(() => ArrayMapperImplementation.Map<OrderItem>(values));

        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal("Quantity must be 1-1000", ex.InnerException.Message);
    }

    [Fact]
    public void Map_ProductWithInvalidSku_ThrowsArgumentException()
    {
        // Arrange
        string[] values = ["AB", "99.99", "Electronics", "50"];

        // Act & Assert
        var ex = Assert.Throws<TargetInvocationException>(() => ArrayMapperImplementation.Map<Product>(values));
        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal("SKU must be 3+ characters", ex.InnerException.Message);
    }

    [Fact]
    public void Map_ProductWithInvalidPrice_ThrowsArgumentException()
    {
        // Arrange
        string[] values = ["ABC123", "-1.00", "Electronics", "50"];

        // Act & Assert
        var ex = Assert.Throws<TargetInvocationException>(() => ArrayMapperImplementation.Map<Product>(values));
        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal("Price must be positive", ex.InnerException.Message);
    }

    [Fact]
    public void Map_UserProfileWithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        string[] values = ["", "30", "john@example.com", "true", "2023-01-01"];

        // Act & Assert
        var ex = Assert.Throws<TargetInvocationException>(() => ArrayMapperImplementation.Map<UserProfile>(values));
        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal("Name cannot be empty", ex.InnerException.Message);
    }

    [Fact]
    public void Map_UserProfileWithInvalidAge_ThrowsArgumentException()
    {
        // Arrange
        string[] values = ["John Doe", "17", "john@example.com", "true", "2023-01-01"];

        // Act & Assert
        var ex = Assert.Throws<TargetInvocationException>(() => ArrayMapperImplementation.Map<UserProfile>(values));
        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal("Age must be 18-120", ex.InnerException.Message);
    }
}
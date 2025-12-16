using System.Collections.Concurrent;
using System.Reflection;

namespace ArrayMapper;

public static class ArrayMapperImplementation  // ONE class for ALL your DTOs
{
    // Stores property info for each class type (cached forever)
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propertyCache = new();

    public static T Map<T>(string[] values) where T : new()
    {
        // Step 1: Get cached properties for this class (or cache them)
        if (!_propertyCache.TryGetValue(typeof(T), out var properties))
        {
            properties = typeof(T).GetProperties()
                .Where(p => p.CanWrite)  // Only properties with setters
                .Take(values.Length)     // Match your array size
                .ToArray();
            _propertyCache[typeof(T)] = properties;
        }

        // Step 2: Validate length
        if (values.Length != properties.Length)
            throw new ArgumentException($"Expected {properties.Length} values");

        // Step 3: Create object and fill properties (one loop)
        var obj = new T();
        for (int i = 0; i < values.Length; i++)
        {
            var value = Convert.ChangeType(values[i], properties[i].PropertyType);
            properties[i].SetValue(obj, value);
        }
        return obj;
    }
}

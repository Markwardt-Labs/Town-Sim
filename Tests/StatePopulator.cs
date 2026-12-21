namespace Markwardt.TownSim;

/// <summary>Fills every writable member of a state object with something other than its default, to prove that all of it is saved and sent.</summary>
internal sealed class StatePopulator
{
    private readonly Stack<Type> building = new();

    /// <summary>Makes a value of a type with every member set.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The value.</returns>
    public object? Make(Type type)
    {
        Type? nullable = Nullable.GetUnderlyingType(type);

        if (nullable is not null)
        {
            return Make(nullable);
        }

        if (type == typeof(string))
        {
            return "word";
        }

        if (type == typeof(Attires))
        {
            return Attires.Dressed(Appearances.Farmer(3)) with { Mode = HelmetMode.Always };
        }

        if (type == typeof(bool))
        {
            return true;
        }

        if (type == typeof(int))
        {
            return 3;
        }

        if (type == typeof(long))
        {
            return 3L;
        }

        if (type == typeof(float))
        {
            return 2.5f;
        }

        if (type == typeof(double))
        {
            return 2.5;
        }

        if (type == typeof(byte))
        {
            return (byte)2;
        }

        if (type.IsEnum)
        {
            return Enum.GetValues(type).Cast<object>().Last();
        }

        if (type.IsArray)
        {
            Type element = type.GetElementType()!;
            Array array = Array.CreateInstance(element, 2);
            array.SetValue(Make(element), 0);
            array.SetValue(Make(element), 1);
            return array;
        }

        if (type.IsGenericType)
        {
            Type definition = type.GetGenericTypeDefinition();
            Type[] arguments = type.GetGenericArguments();

            if (definition == typeof(List<>) || definition == typeof(HashSet<>))
            {
                System.Collections.IEnumerable? items = (System.Collections.IEnumerable?)Activator.CreateInstance(type);
                type.GetMethod("Add")!.Invoke(items, [Make(arguments[0])]);
                return items;
            }

            if (definition == typeof(Dictionary<,>))
            {
                object dictionary = Activator.CreateInstance(type)!;
                type.GetMethod("Add")!.Invoke(dictionary, [Key(arguments[0]), Make(arguments[1])]);
                return dictionary;
            }
        }

        if (building.Contains(type))
        {
            return Activator.CreateInstance(type);
        }

        building.Push(type);

        try
        {
            object value = Activator.CreateInstance(type)!;

            foreach (PropertyInfo property in Settable(type))
            {
                property.SetValue(value, Make(property.PropertyType));
            }

            return value;
        }
        finally
        {
            building.Pop();
        }
    }

    /// <summary>Lists the members of a type that a save writes and reads back.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The properties with a public setter that are not left out of saves.</returns>
    public IEnumerable<PropertyInfo> Settable(Type type)
        => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.SetMethod is { IsPublic: true } && property.GetCustomAttribute<JsonIgnoreAttribute>() is null && property.GetIndexParameters().Length == 0);

    /// <summary>Lists the members of a type that a save would write but could never read back.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The properties that are lost in a round trip.</returns>
    public IEnumerable<PropertyInfo> Lost(Type type)
        => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetCustomAttribute<JsonIgnoreAttribute>() is null && property.GetIndexParameters().Length == 0
                && (property.SetMethod is null || !property.SetMethod.IsPublic)
                && (property.PropertyType.IsValueType || property.PropertyType == typeof(string)));

    private object Key(Type type)
        => type == typeof(string) ? "key" : type == typeof(int) ? 5 : Make(type)!;
}

using System.Reflection;
using VGN.Api;

namespace VGN.Reflection;

public class ReflectionHelper
{
    public static List<Component> components = new();

    public static List<Component> GetComponents()
    {
        Type baseType = typeof(Component);

        var derivedTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract);

        foreach (var component in derivedTypes)
        {
            var instance = (Component)Activator.CreateInstance(component)!;

            components.Add(instance);
        }

        return components;
    }
}
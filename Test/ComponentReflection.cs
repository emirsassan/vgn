using System.Reflection;
using VGN.Api;

namespace VGN.Test;

public class ReflectionTest
{
    public static void Test(string[] args)
    {
        Type baseType = typeof(Component);

        var derivedTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract);

        foreach (var component in derivedTypes)
        {
            var instance = (Component)Activator.CreateInstance(component)!;
            instance?.onDraw();
        }
    }
}
using Raylib_cs;
using VGN.Reflection;

namespace VGN;

public class Program
{
    [STAThread]
    public static void Main()
    {
        Raylib.InitWindow(800, 480, "Hello World");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();

            foreach (var comp in ReflectionHelper.GetComponents())
            {
                comp.onDraw();
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
using VGN.Api;
using Raylib_cs;
using VGN.Bus.Events;

namespace VGN.Test;

public class DialogBox : Component
{

    public DialogBox()
    {
        bus.Subscribe<DamageEvent>(OnDamage);
    }

    public override void onDraw()
    {
        Raylib.ClearBackground(Color.White);

        Raylib.DrawText("Hello, world!", 12, 12, 20, Color.Black);

        Raylib.DrawRectangle(50, 50, 300, 50, Color.Blue);
    }

    private void OnDamage(DamageEvent @event)
    {
        Console.WriteLine($"damage aldim {@event.amount}");
    }
}
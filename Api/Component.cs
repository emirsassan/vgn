using VGN.Bus;

namespace VGN.Api;

public abstract class Component
{
    public MessageBus bus = new();

    public abstract void onDraw();
}
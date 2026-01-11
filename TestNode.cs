using Godot;

[Tool]
public partial class TestNode : AnimatedSprite2D
{
    public override void _Ready()
    {
        PropertyListChanged += OnPropertyListChanged;
    }

    private void OnPropertyListChanged()
    {
        if (!IsInstanceValid(this))
        {
            GD.Print("TestNode is not valid");
        }

        GD.Print($"Sprite frames: {SpriteFrames}");
    }
}

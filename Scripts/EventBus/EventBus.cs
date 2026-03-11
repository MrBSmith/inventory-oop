using Godot;

public partial class EventBus : Node {
    public static EventBus Instance;

    public override void _Ready() {
        Instance = this;
    }
}

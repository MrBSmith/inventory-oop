using Godot;

public partial class EventBus : Node {
	public static EventBus Instance;

	[Signal] public delegate void EquipmentPreviewRequestEventHandler(Equipment equipment);
	[Signal] public delegate void EquipmentPreviewStartedEventHandler(Stats stats_diff);
	[Signal] public delegate void EquipmentPreviewEndedEventHandler();

	public override void _EnterTree() {
		Instance = this;
	}
}

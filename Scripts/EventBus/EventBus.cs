using Godot;

public partial class EventBus : Node {
	public static EventBus Instance;

	[Signal] public delegate void EquipmentRequestEventHandler(Equipment equipment);
	[Signal] public delegate void UnequipmentRequestEventHandler(Equipment equipment);
	[Signal] public delegate void EquipmentPreviewRequestEventHandler(Equipment equipment);
	[Signal] public delegate void EquipmentPreviewStartedEventHandler(CharacterPreview preview);
	[Signal] public delegate void EquipmentPreviewFailedEventHandler();
	[Signal] public delegate void EquipmentPreviewEndedEventHandler();

	public override void _EnterTree() {
		Instance = this;
	}
}

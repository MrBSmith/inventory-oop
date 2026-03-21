using Godot;

[GlobalClass] public partial class Backend : Node {
	[Export] public Character character;
	[Export] public Inventory inventory;

	public override void _Ready() {
		EventBus.Instance.EquipmentPreviewRequest += character.SimulateEquipment;
	}
}

using Godot;

[GlobalClass] public partial class Backend : Node {
	[Export] public Character character;
	[Export] public Inventory inventory;

	public override void _Ready() {
		EventBus.Instance.EquipmentPreviewRequest += character.SimulateEquipment;
		EventBus.Instance.EquipmentRequest += (Equipment e) => {
            if (character.CanEquip(e)) {
                EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewEnded);
                character.Equip(e, inventory);
            }
		};
		EventBus.Instance.UnequipmentRequest += (Equipment e) => {
			if (inventory.CanFit(e)) {
                EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewEnded);
				character.Unequip(e, inventory);
			}
		};
	}
}

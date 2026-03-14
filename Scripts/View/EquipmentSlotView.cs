using Godot;

[GlobalClass] public partial class EquipmentSlotView : Control {
	[Export] private EquipmentSlotType slotType;
	[Export] private EquipmentView equipmentView;
	private EquipmentSlot equipmentSlot;

	public void Feed(EquipmentSlot slot) {
		equipmentSlot = slot;
		Equipment equipment = (slot != null) ? slot.equipment : null;
		equipmentView.Feed(equipment);
	}

	public void Feed(Equipment equipment) {
		equipmentView.Feed(equipment);
	}
}

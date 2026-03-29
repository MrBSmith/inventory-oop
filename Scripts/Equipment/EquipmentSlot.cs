using Godot;

[GlobalClass] public partial class EquipmentSlot : SlotBase {
	[Signal] public delegate void EquipmentChangedEventHandler(EquipmentSlot Slot);

	public override bool CanAddItem(Equipment e) {
		if (e == null) return false;
		return (CanFit(e.slotTypeFlag) && IsEmpty());
	}

	public override bool CanFit(EquipmentSlotType flag) {
		return (flag & slotTypeFlag) != 0 || slotTypeFlag == 0;
	}

	public override void AddItem(Equipment e) {
		if (!CanAddItem(e)) {
			GD.PushError("Cannot equip the given item in slot, abort");
			return;
		}

		item = e;
		EmitSignal(SignalName.EquipmentChanged, item);
	}

	public override void RemoveItem() {
		if (item != null) {
			item = null;
			EmitSignal(SignalName.EquipmentChanged, null);
		}
	}

	public override bool IsEmpty() {
		return (item == null);
	}
}

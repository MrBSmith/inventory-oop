using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class Inventory : InventoryBase {
	[Export] private Array<EquipmentSlot> slots = new();

	public override void RemoveItem(Equipment item) {
		foreach (EquipmentSlot slot in slots) {
			if (slot.item == item) {
				slot.RemoveItem();
                EmitSignal(SignalName.InventoryChanged);
                break;
			}
		}
	}

	public override void AddItem(Equipment item) {
		foreach (EquipmentSlot slot in slots) {
			if (slot.CanAddItem(item)) {
				slot.AddItem(item);
                EmitSignal(SignalName.InventoryChanged);
                break;
			}
		}
	}

	public override bool CanFit(Equipment item) {
		foreach (EquipmentSlot slot in slots) {
			if (slot.CanAddItem(item)) {
				return true;
			}
		}
		return false;
	}

	public override int GetUsedSlotsCount() {
		int count = 0;
		foreach(EquipmentSlot slot in slots) {
			if (!slot.IsEmpty()) {
				count++;
			}
		}
		return count;
	}

	public override int GetSlotsCount() {
		return slots.Count;
	}

	public override Array<Equipment> GetItems() {
		Array<Equipment> items = new();
		foreach (EquipmentSlot slot in slots) {
			if (!slot.IsEmpty()) {
				items.Add(slot.item);
			}
		}
		return items;
	}

	public override Array<SlotBase> GetSlots() {
		return new Array<SlotBase>(slots.Select(slot => (SlotBase)slot));
	}

	public SlotBase getFirstEmptySlot() {
		foreach (EquipmentSlot slot in slots) {
			if (slot.IsEmpty()) {
				return slot;
			}
		}
		return null;
	}
}

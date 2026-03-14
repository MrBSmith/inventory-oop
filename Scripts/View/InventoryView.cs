using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class InventoryView : HBoxContainer {
	[Signal] public delegate void InventoryChangedEventHandler();

	private Inventory inventory;

	public void Feed(Inventory inv) {
		inventory = inv;
		_Update();
	}

	public void _Update() {
		Array<EquipmentSlotView> slots = new Array<EquipmentSlotView>(
			GetChildren().OfType<EquipmentSlotView>()
		);

		for (int i = 0; i < slots.Count; i++) {
			EquipmentSlotView slot = slots[i];
			Equipment item = i < inventory.items.Count ? inventory.items[i] : null;
			slot.Feed(item);
		}
	}
}

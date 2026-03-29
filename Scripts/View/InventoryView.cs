using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class InventoryView : HBoxContainer {
	[Signal] public delegate void InventoryChangedEventHandler();

	private Array<EquipmentSlotView> slotsViews;
	private Inventory inventory;

	public void Feed(Inventory inv) {
		slotsViews = new Array<EquipmentSlotView>(GetChildren().OfType<EquipmentSlotView>());
		inventory = inv;
        inventory.InventoryChanged += _Update;

		_Update();

		foreach(EquipmentSlotView slotView in slotsViews) {
            var view = slotView;
			slotView.MouseEntered += () => {
				var slot = slotView.equipmentSlot;
				var equipment = (slot != null) ? slot.item : null;
				if (equipment != null) {
					EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewRequest, equipment);
				}
			};
			slotView.MouseExited += () => {
				var slot = slotView.equipmentSlot;
				var equipment = (slot != null) ? slot.item : null;
				if (equipment != null) {
					EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewEnded);
				}
			};
            slotView.Clicked += () => {
				var slot = slotView.equipmentSlot;
				var equipment = (slot != null) ? slot.item : null;
				if (equipment != null) {
					EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentRequest, equipment);
				}
            };
		}
	}

	public void _Update() {
		Array<SlotBase> slots = inventory.GetSlots();
		for (int i = 0; i < slotsViews.Count; i++) {
			EquipmentSlotView slotView = slotsViews[i];
			SlotBase slot = i < slots.Count ? slots[i] : null;
			slotView.Feed(slot);
		}
	}
}

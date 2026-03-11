using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class InventoryView : HBoxContainer {
	[Signal] public delegate void InventoryChangedEventHandler();

    private Inventory _inventory;
    public Inventory inventory {
        get => _inventory;
        set {
            if (value != _inventory) {
                _inventory = value;
                EmitSignal(SignalName.InventoryChanged, _inventory);
            }
        }
    }

    public void _UpdateInventory(Inventory inv) {
        Array<EquipmentSlot> slots = new Array<EquipmentSlot>(
            GetChildren().OfType<EquipmentSlot>()
        );

        for (int i = 0; i < slots.Count; i++) {
            EquipmentSlot slot = slots[i];
            Equipment item = i < inventory.items.Count ? inventory.items[i] : null;
            slot.Feed(item);
        }
    }
}

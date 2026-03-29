using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class InventoryPreview : InventoryBase {
    private Inventory _inner;
    private Array<SlotBase> _virtualSlots;

    public InventoryPreview(Inventory real) {
        _inner = real;

        var realSlots = _inner.GetSlots();
        _virtualSlots = new Array<SlotBase>{};

        foreach (SlotBase slot in realSlots) {
            _virtualSlots.Add(new EquipmentSlotPreview { item = slot.item });
        }
    }

    public override int GetSlotsCount() {
        return _virtualSlots.Count;
    }

    public override int GetUsedSlotsCount() {
        int count = 0;
        foreach(EquipmentSlot slot in _virtualSlots) {
            if (!slot.IsEmpty()) {
                count++;
            }
        }
        return count;
    }

    public override bool CanFit(Equipment item) {
        return _virtualSlots.Any(s => s.CanAddItem(item));
    }

    public override void AddItem(Equipment item) {
        var emptySlot = _virtualSlots.FirstOrDefault(s => s.IsEmpty());
        if (emptySlot != null) {
            ((EquipmentSlotPreview)emptySlot).item = item;
        }
    }

    public override void RemoveItem(Equipment item) {
        foreach(EquipmentSlot slot in _virtualSlots) {
            if (slot.item == item) {
                slot.RemoveItem();
                break;
            }
        }
    }

    public override Array<SlotBase> GetSlots() => _virtualSlots;

    public override Array<Equipment> GetItems() {
        Array<Equipment> items = new();
        foreach (EquipmentSlot slot in _virtualSlots) {
            if (!slot.IsEmpty()) {
                items.Add(slot.item);
            }
        }
        return items;
    }
}

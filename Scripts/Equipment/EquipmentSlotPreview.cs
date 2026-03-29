using Godot;

[GlobalClass] public partial class EquipmentSlotPreview : SlotBase {
    public override bool IsEmpty() => item == null;

    public override void RemoveItem() {
        item = null;
    }

    public override void AddItem(Equipment e) {
        if (CanAddItem(e)) {
            item = e;
        }
    }

    public override bool CanAddItem(Equipment e) {
        return e != null && CanFit(e.slotTypeFlag);
    }

    public override bool CanFit(EquipmentSlotType flag) {
        return (slotTypeFlag & flag) != 0;
    }
}

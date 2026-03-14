using Godot;

[GlobalClass] public partial class EquipmentSlot : Resource {
    [Export] public Equipment equipment = null;
    [Export] public EquipmentSlotType slotTypeFlag;

	[Signal] public delegate void EquipmentChangedEventHandler(EquipmentSlot Slot);

    public bool CanEquip(EquipmentSlotType flag) {
        return (flag & slotTypeFlag) != 0;
    }

    public void Equip(Equipment e) {
        if (!CanEquip(e.slotTypeFlag)) {
            GD.PushError("Cannot equip the given item in slot, abort");
            return;
        }

        equipment = e;
        EmitSignal(SignalName.EquipmentChanged, equipment);
    }

    public void Unequip() {
        if (equipment != null) {
            equipment = null;
            EmitSignal(SignalName.EquipmentChanged, null);
        }
    }
}

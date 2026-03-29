using Godot;

[GlobalClass] public abstract partial class SlotBase : Resource {
	[Export] public Equipment item;
	[Export] public EquipmentSlotType slotTypeFlag;
	public abstract bool IsEmpty();
	public abstract void RemoveItem();
	public abstract void AddItem(Equipment e);
	public abstract bool CanAddItem(Equipment e);
	public abstract bool CanFit(EquipmentSlotType flag);
}

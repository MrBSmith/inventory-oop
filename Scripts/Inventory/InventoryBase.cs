using Godot;
using Godot.Collections;

[GlobalClass] public abstract partial class InventoryBase : Resource {
    public abstract int GetSlotsCount();
    public abstract int GetUsedSlotsCount();
    public abstract bool CanFit(Equipment item);
    public abstract void AddItem(Equipment item);
    public abstract void RemoveItem(Equipment item);
    public abstract Array<Equipment> GetItems();
    public abstract Array<SlotBase> GetSlots();

    [Signal] public delegate void InventoryChangedEventHandler();
}

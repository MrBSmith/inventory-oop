using Godot;
using Godot.Collections;

[GlobalClass] public abstract partial class CharacterBase : Resource {
	public abstract Stats GetTotalStats();
	public abstract Array<Equipment> GetEquippedItems();
	public abstract Array<SlotBase> GetEquipmentSlots();
	public abstract void Equip(Equipment equipment, InventoryBase inventory);
	public abstract void Unequip(Equipment equipment, InventoryBase inventory);

	[Signal] public delegate void EquipmentChangedEventHandler();
	[Signal] public delegate void StatsChangedEventHandler();

	public void RunEquipCascade(InventoryBase inventory) {
		while (true) {
			bool changed = false;

			GD.Print(GetEquippedItems().Count);
			foreach (var item in GetEquippedItems()) {
				Stats currentStats = GetTotalStats();
				if (!currentStats.meetsRequirments(item.requirements)) {
					Unequip(item, inventory);
					changed = true;
					break;
				}
			}
			if (changed == false) break;
		}
	}
}

using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class Character : CharacterBase {
	[Export] private Array<EquipmentSlot> slots = new Array<EquipmentSlot> {};

	private Stats _stats;
	[Export] public Stats stats {
		get => _stats;
		set {
			if (value != _stats) {
				_stats = value;
				EmitSignal(SignalName.StatsChanged, _stats);
			}
		}
	}

	public bool CanEquip(Equipment equipment) {
		if (equipment == null) return false;
		EquipmentSlot slot = GetSlot(equipment.slotTypeFlag);
		Stats stats = GetTotalStats();
		return (slot != null && stats.meetsRequirments(equipment.requirements));
	}

	public override void Equip(Equipment equipment, InventoryBase inventory) {
		if (equipment == null) return;

		EquipmentSlot slot = GetSlot(equipment.slotTypeFlag);

		if (slot != null) {
			inventory.RemoveItem(equipment);
			slot.AddItem(equipment);
			RunEquipCascade(inventory);
			EmitSignal(SignalName.EquipmentChanged);
		}
	}

	public override void Unequip(Equipment item, InventoryBase inventory) {
		EquipmentSlot slot = slots.FirstOrDefault(n => n.item == item);
		if (slot != null && inventory.CanFit(item)) {
			inventory.AddItem(item);
			slot.RemoveItem();
			var items = GetEquippedItems();
			EmitSignal(SignalName.EquipmentChanged);
		}
	}

	public void SimulateEquipment(Equipment equipment) {
		if (!CanEquip(equipment)) {
			EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewFailed);
			return;
		}
		var preview = new CharacterPreview(this, equipment);
		var previewStats = preview.GetTotalStats();
		var diff = previewStats.Substract(GetTotalStats());
		if (equipment != null) {
			EventBus.Instance.EmitSignal(EventBus.SignalName.EquipmentPreviewStarted, preview);
		}
	}

	public EquipmentSlot GetSlot(EquipmentSlotType slotTypeFlag) {
		return slots.FirstOrDefault(s => s.CanFit(slotTypeFlag));
	}

	public override Stats GetTotalStats() {
		Stats result = (stats != null) ? (Stats)stats.Duplicate() : new Stats();

		foreach(Equipment e in GetEquippedItems()) {
			if (e == null) continue;
			result = result.Add(e.stats);
		}

		return result;
	}

	public override Array<Equipment> GetEquippedItems() {
		var items = new Array<Equipment> {};
		foreach (EquipmentSlot slot in slots) {
			var item = slot.item;
			if (item != null) {
				items.Add(item);
			}
		}
		return items;
	}

	public override Array<SlotBase> GetEquipmentSlots() {
		return new Array<SlotBase>(slots.Select(slot => (SlotBase)slot));
	}
}

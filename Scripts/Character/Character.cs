using Godot;
using Godot.Collections;

[GlobalClass] public partial class Character : Resource {
	[Signal] public delegate void EquipmentChangedEventHandler();
	[Signal] public delegate void StatsChangedEventHandler();

	[Export] public Array<EquipmentSlot> slots = new Array<EquipmentSlot> {
		new EquipmentSlot { slotTypeFlag = EquipmentSlotType.RightHand, },
		new EquipmentSlot { slotTypeFlag = EquipmentSlotType.Torso, },
	};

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

	public void Equip(Equipment equipment) {
		if (equipment == null) {
			return;
		}

		EquipmentSlot slot = FindValidEquipmentSlot(equipment.slotTypeFlag);

		if (slot != null) {
			slot.Equip(equipment);
		}
	}

	public void Unequip(EquipmentSlotType slotTypeFlag) {
		EquipmentSlot slot = FindValidEquipmentSlot(slotTypeFlag);
		slot.Unequip();
	}

	public void SimulateEquipment(Equipment equipment) {
		if (equipment != null) {
			EventBus.Instance.EmitSignal(
				EventBus.SignalName.EquipmentPreviewStarted, equipment.stats
			);
		}
	}

	private EquipmentSlot FindValidEquipmentSlot(EquipmentSlotType slotTypeFlag) {
		foreach (EquipmentSlot slot in slots) {
			if (slot.CanEquip(slotTypeFlag)) {
				return slot;
			}
		}
		return null;
	}

	public EquipmentSlot GetSlot(EquipmentSlotType slotTypeFlag) {
		foreach (EquipmentSlot slot in slots) {
			return slot;
		}
		return null;
	}

	public Stats GetStatsWithModifiers() {
		Stats result = (stats != null) ? (Stats)stats.Duplicate() : new Stats();

		foreach(Equipment e in GetEquipment()) {
			if (e == null) continue;
			result.Add(e.stats);
		}

		return result;
	}

	public Array<Equipment> GetEquipment() {
		return new Array<Equipment> {};
	}
}

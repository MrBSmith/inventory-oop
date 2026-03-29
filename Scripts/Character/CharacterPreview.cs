using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class CharacterPreview : CharacterBase {
	private readonly Character _inner;
	private Equipment _previewEquipment;
	private Array<Equipment> _virtuallyUnequipped = new();
	private Array<EquipmentSlotPreview> _virtualSlots = new();
	private Stats stats;
	private InventoryPreview _virtualInventory;

	public CharacterPreview(Character realCharacter, Equipment previewEquipment) {
		_inner = realCharacter;
		_previewEquipment = previewEquipment;

		stats = _inner.GetTotalStats();
		Array<SlotBase> realSlots = _inner.GetEquipmentSlots();
		_virtualSlots = new Array<EquipmentSlotPreview>{};

		for (int i = 0; i < realSlots.Count; i++) {
			_virtualSlots.Add(new EquipmentSlotPreview {
				slotTypeFlag = realSlots[i].slotTypeFlag,
				item = realSlots[i].item
			});
		}

		var displaced = _inner.GetEquippedItems().FirstOrDefault(
			e => (e.slotTypeFlag & _previewEquipment.slotTypeFlag) != 0
		);

		if (displaced != null) {
            Unequip(displaced, _virtualInventory);
		}

		Equip(_previewEquipment, _virtualInventory);
	}
	
	public override void Equip(Equipment item, InventoryBase inv) {
		stats = stats.Add(item.stats);
		RunEquipCascade(inv);
	}

	public override void Unequip(Equipment item, InventoryBase _inv) {
		_virtuallyUnequipped.Add(item);
		stats = stats.Substract(item.stats);
	}

	public override Stats GetTotalStats() => stats;

	public override Array<Equipment> GetEquippedItems() {
		var result = new Array<Equipment>();

		foreach (var slot in _inner.GetEquipmentSlots()) {
            var item = slot.item;
            if (item != null && !IsEquipmentRemoved(item)) {
                result.Add(item);
            }
		}
		return result;
	}

	public override Array<SlotBase> GetEquipmentSlots() {
		return new Array<SlotBase>(_virtualSlots.Select(slot => (SlotBase)slot));
	}

	public bool IsEquipmentRemoved(Equipment equipment) {
        return _virtuallyUnequipped.Any(item => item == equipment && item != null);
	}
}

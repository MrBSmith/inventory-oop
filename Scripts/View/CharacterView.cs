using Godot;
using Godot.Collections;

[GlobalClass] public partial class CharacterView : HBoxContainer {
	[Export] private Array<EquipmentSlotView> slotViews;
	[Export] private StatsView statsView;
	[Export] private Character character;

	public override void _Ready() {
		_Update();
		EventBus.Instance.EquipmentPreviewStarted += statsView.FeedDiff;
		EventBus.Instance.EquipmentPreviewEnded += () => statsView.FeedDiff(null);
	}

	public void Feed(Character c) {
		character = c;
		_Update();
	}

	private void _Update() {
		_UpdateStats();
		_UpdateSlots();
	}

	private void _UpdateStats() {
		Stats stats = character != null ? character.GetStatsWithModifiers() : null;
		statsView.Feed(stats);
	}

	private void _UpdateSlots() {
		Array<EquipmentSlot> slots = (character != null) ? character.slots : new Array<EquipmentSlot>{};
		for (int i = 0; i < slotViews.Count; i++) {
			EquipmentSlot slot = (i < slots.Count) ? slots[i] : null;
			EquipmentSlotView slotView = (i < slotViews.Count) ? slotViews[i] : null;
			slotView.Feed(slot);
		}
	}
}

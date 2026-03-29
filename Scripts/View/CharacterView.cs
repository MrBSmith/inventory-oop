using Godot;
using Godot.Collections;

[GlobalClass] public partial class CharacterView : HBoxContainer {
	[Export] private Array<EquipmentSlotView> slotViews;
	[Export] private StatsView statsView;
	[Export] private CharacterBase character;
	[Export] private Label requirmentsNotMetLabel;

	private CharacterPreview preview;

	public override void _Ready() {
		_Update();

		EventBus.Instance.EquipmentPreviewFailed += requirmentsNotMetLabel.Show;
		EventBus.Instance.EquipmentPreviewStarted += (CharacterPreview p) => {
			preview = p;
			_Update();
		};

		EventBus.Instance.EquipmentPreviewEnded += () => {
			preview = null;
			requirmentsNotMetLabel.Hide();
			_Update();
		};

		foreach (EquipmentSlotView slot in slotViews) {
			var currentSlot = slot;
			slot.Clicked += () => {
				EventBus.Instance.EmitSignal(
					EventBus.SignalName.UnequipmentRequest,
					currentSlot.equipmentSlot.item
				);
			};
		}
	}

	public void Feed(CharacterBase c) {
		character = c;
		character.EquipmentChanged += () => {
			preview = null;
			_Update();
		};
		_Update();
	}

	private void _Update() {
		_UpdateStats();
		_UpdateSlots();
	}

	private void _UpdateStats() {
		Stats stats = character != null ? character.GetTotalStats() : null;
		Stats diff = (stats != null && preview != null) ? preview.GetTotalStats().Substract(stats) : null;
		statsView.Feed(stats);
		statsView.FeedDiff(diff);
	}

	private void _UpdateSlots() {
		Array<SlotBase> slots = (character != null) ? character.GetEquipmentSlots() : new Array<SlotBase>{};
		for (int i = 0; i < slotViews.Count; i++) {
			SlotBase slot = (i < slots.Count) ? slots[i] : null;
			EquipmentSlotView slotView = (i < slotViews.Count) ? slotViews[i] : null;
			Equipment item = (slot != null) ? slot.item : null;
			Color color = (preview != null && preview.IsEquipmentRemoved(item)) ? Colors.Red : Colors.White;
			slotView.equipmentView.Modulate = color;
			slotView.Feed(slot);
		}
	}
}

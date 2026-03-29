using Godot;

[GlobalClass] public partial class EquipmentSlotView : Control {
    [Signal] public delegate void ClickedEventHandler();

	[Export] private EquipmentSlotType slotType;
	[Export] public EquipmentView equipmentView;
	public SlotBase equipmentSlot;

	public void Feed(SlotBase slot) {
		equipmentSlot = slot;
		Equipment equipment = (slot != null) ? slot.item : null;
		equipmentView.Feed(equipment);
	}

    public override void _GuiInput(InputEvent @event) {
        if (@event.IsActionPressed("click")) {
            EmitSignal(SignalName.Clicked);
        }
    }
}

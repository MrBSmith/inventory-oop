using Godot;

[GlobalClass] public partial class View : Control {
	[Export] private CharacterView characterView;
	[Export] private InventoryView inventoryView;

	public void Feed(Character chara, Inventory inv) {
		characterView.character = chara;
		inventoryView.inventory = inv;
	}
}

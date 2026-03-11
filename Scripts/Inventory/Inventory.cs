using Godot;
using Godot.Collections;

[GlobalClass] public partial class Inventory : Resource {
	[Export] public Array<Equipment> items = new Array<Equipment>();

    public void removeItem(Equipment item) {
        this.items.Remove(item);
    }
}

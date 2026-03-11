using Godot;

public partial class EquipmentSlot : Control {
	[Export] private Equipment equipment;
	[Export] private TextureRect texture_rect;

	public void Feed(Equipment e) {
		equipment = e;
		_Update();
	}

	public void _Update() {
		Texture2D texture = equipment != null ? equipment.texture : null;
		texture_rect.SetTexture(texture);
	}
}

using Godot;

[GlobalClass] public partial class EquipmentView : MarginContainer {
	[Export] private TextureRect textureRect;
	
	private Equipment equipment;

	public override void _Ready() {
		_Update();
	}

	public void Feed(Equipment e) {
		if (equipment != null) {
			equipment.Changed -= _Update;
		}
		equipment = e;
		if (equipment != null) {
			equipment.Changed += _Update;
		}
		_Update();
	}

	private void _Update() {
		Texture2D texture = equipment != null ? equipment.texture : null;
		textureRect.SetTexture(texture);
	}
}

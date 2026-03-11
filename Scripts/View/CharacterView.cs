using Godot;
using Godot.Collections;

[GlobalClass] public partial class CharacterView : HBoxContainer {
	[Export] private EquipmentSlot weaponSlot;
	[Export] private EquipmentSlot armorSlot;
    [Export] private VBoxContainer statLabelContainer;

	private Character _character;
	[Export] public Character character {
		get => _character;
		set {
			if (value != _character) {
				_character = value;
				_Update();
			}
		}
	}

	public override void _Ready() {
		_Update();
	}

	private void _Update() {
		Weapon weapon = character != null ? character.weapon : null;
		Armor armor = character != null ? character.armor : null;

		_UpdateWeapon(weapon);
		_UpdateArmor(armor);
	}

	private void _UpdateWeapon(Weapon weapon) {
		weaponSlot.Feed(weapon);
	}

	private void _UpdateArmor(Armor armor) {
		armorSlot.Feed(armor);
	}
}

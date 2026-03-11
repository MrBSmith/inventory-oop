using Godot;

[GlobalClass] public partial class Character : Resource {
	[Signal] public delegate void WeaponChangedEventHandler(Weapon weapon);
	[Signal] public delegate void ArmorChangedEventHandler(Armor armor);

	private Weapon _weapon;
	[Export] public Weapon weapon {
		get => _weapon;
		set {
			if (value != _weapon) {
				_weapon = value;
				EmitSignal(SignalName.WeaponChanged, _weapon);
			}
		}
	}

	private Armor _armor;
	[Export] public Armor armor {
		get => _armor;
		set {
			if (value != _armor) {
				_armor = value;
				EmitSignal(SignalName.ArmorChanged, _weapon);
			}
		}
	}
	[Export] private Stats stats;

	public void equip(Equipment equipment) {
		switch (equipment) {
			case Weapon w: weapon = w; break;
			case Armor a:  armor = a;  break;
			default:
				GD.PushError("Invalid equipment type");
				break;
		}
	}
}

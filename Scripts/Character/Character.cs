using Godot;

[GlobalClass] public partial class Character : Resource {
	[Signal] public delegate void WeaponChangedEventHandler(Weapon weapon);
	[Signal] public delegate void ArmorChangedEventHandler(Armor armor);
	[Signal] public delegate void StatsChangedEventHandler(Stats stats);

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

	private Stats _stats;
	[Export] public Stats stats {
        get => _stats;
        set {
            if (value != _stats) {
                _stats = value;
				EmitSignal(SignalName.StatsChanged, _stats);
            }
        }
    }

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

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
		Stats stats = character != null ? character.stats : null;

		_UpdateWeapon(weapon);
		_UpdateArmor(armor);
		_UpdateStatLabels(stats);
	}

	private void _UpdateWeapon(Weapon weapon) {
		weaponSlot.Feed(weapon);
	}

	private void _UpdateArmor(Armor armor) {
		armorSlot.Feed(armor);
	}

	private void _UpdateStatLabels(Stats stats) {
		if (stats == null) return;
		Array<Node> labels = statLabelContainer.GetChildren();
		CSharpScript script = (CSharpScript)stats.GetScript();
		Array<Dictionary> statsProperties = script.GetScriptPropertyList();

		for (int i = 0; i < statsProperties.Count; i++) {
			if (i >= labels.Count) { break; }
			Label label = labels[i] as Label;
			Dictionary property = statsProperties[i];
			string propertyName = property["name"].AsString();
			int value = stats.Get(propertyName).AsInt32();
			label.Text = $"{propertyName} : {value}";
		}
	}
}

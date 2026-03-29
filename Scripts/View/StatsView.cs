using Godot;
using System;

[GlobalClass] public partial class StatsView : HBoxContainer {
	[Export] private Label maxHpLabel;
	[Export] private Label hpLabel;
	[Export] private Label defenseLabel;
	[Export] private Label strengthLabel;
	[Export] private Label diffMaxHpLabel;
	[Export] private Label diffHpLabel;
	[Export] private Label diffDefenseLabel;
	[Export] private Label diffStrengthLabel;

	private Stats stats;
	private Stats diff;

	public void Feed(Stats newStats) {
		if (stats != null) {
			stats.Changed -= _Update;
		}
		stats = newStats;
		_Update();

		if (stats != null) {
			stats.Changed += _Update;
		}
	}

	public void FeedDiff(Stats newDiff) {
		if (diff != null) {
			diff.Changed -= _Update;
		}
		diff = newDiff;
		_Update();

		if (diff != null) {
			diff.Changed += _Update;
		}
	}

	private void _Update() {
		if (stats == null) {
			Hide();
			return;
		}
		Show();
        Stats result = (Stats)stats.Duplicate();
		if (diff != null) {
			result = result.Add(diff);
		}

		maxHpLabel.Text = $"Max hp: {result.maxHp}";
		hpLabel.Text = $"Hp: {result.hp}";
		defenseLabel.Text = $"Defense: {result.defense}";
		strengthLabel.Text = $"Force: {result.strength}";

		diffMaxHpLabel.Visible = (diff != null);
		diffHpLabel.Visible = (diff != null);
		diffDefenseLabel.Visible = (diff != null);
		diffStrengthLabel.Visible = (diff != null);

		if (diff == null) {
			return;
		}

		String MaxHpSign = (diff.maxHp >= 0) ? "+" : "-";
		String HpSign    = (diff.hp >= 0) ? "+" : "-";
		String DefSign   = (diff.defense >= 0) ? "+" : "-";
		String StrSign   = (diff.strength >= 0) ? "+" : "-";

		diffMaxHpLabel.Modulate    = (diff.maxHp >= 0) ? Colors.Green : Colors.Red;
		diffHpLabel.Modulate       = (diff.hp >= 0) ? Colors.Green : Colors.Red;
		diffDefenseLabel.Modulate  = (diff.defense >= 0) ? Colors.Green : Colors.Red;
		diffStrengthLabel.Modulate = (diff.strength >= 0) ? Colors.Green : Colors.Red;

		diffMaxHpLabel.Text    = $"({MaxHpSign} {Math.Abs(diff.maxHp)})";
		diffHpLabel.Text       = $"({HpSign} {Math.Abs(diff.hp)})";
		diffDefenseLabel.Text  = $"({DefSign} {Math.Abs(diff.defense)})";
		diffStrengthLabel.Text = $"({StrSign} {Math.Abs(diff.strength)})";
	}
}

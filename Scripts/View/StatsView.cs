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
		maxHpLabel.Text = $"Max hp: {stats.maxHp}";
		hpLabel.Text = $"Hp: {stats.hp}";
		defenseLabel.Text = $"Defense: {stats.defense}";
		strengthLabel.Text = $"Force: {stats.strength}";

		diffMaxHpLabel.Visible = (diff != null);
		diffHpLabel.Visible = (diff != null);
		diffDefenseLabel.Visible = (diff != null);
		diffStrengthLabel.Visible = (diff != null);

		if (diff == null) {
			return;
		}

		String MaxHpSign = (stats.maxHp >= 0) ? "+" : "-";
		String HpSign    = (stats.hp >= 0) ? "+" : "-";
		String DefSign   = (stats.defense >= 0) ? "+" : "-";
		String StrSign   = (stats.strength >= 0) ? "+" : "-";

		diffMaxHpLabel.Modulate    = (stats.maxHp >= 0) ? Colors.Green : Colors.Red;
		diffHpLabel.Modulate       = (stats.hp >= 0) ? Colors.Green : Colors.Red;
		diffDefenseLabel.Modulate  = (stats.defense >= 0) ? Colors.Green : Colors.Red;
		diffStrengthLabel.Modulate = (stats.strength >= 0) ? Colors.Green : Colors.Red;

		diffMaxHpLabel.Text = $"{MaxHpSign} {Math.Abs(diff.maxHp)}";
		diffHpLabel.Text = $"{HpSign} {Math.Abs(diff.hp)}";
		diffDefenseLabel.Text = $"{DefSign} {Math.Abs(diff.defense)}";
		diffStrengthLabel.Text = $"{StrSign} {Math.Abs(diff.strength)}";
	}
}

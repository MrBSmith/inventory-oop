using Godot;

[GlobalClass] public partial class StatsView : VBoxContainer {
	[Export] private Label maxHpLabel;
	[Export] private Label hpLabel;
	[Export] private Label defenseLabel;
	[Export] private Label strengthLabel;

	private Stats stats;

    public void Feed(Stats s) {
        stats = s;
        _Update();
    }

	private void _Update() {
		maxHpLabel.Text = $"Max hp: {stats.maxHp}";
		hpLabel.Text = $"Hp: {stats.hp}";
		defenseLabel.Text = $"Defense: {stats.defense}";
		strengthLabel.Text = $"Force: {stats.strength}";
	}
}

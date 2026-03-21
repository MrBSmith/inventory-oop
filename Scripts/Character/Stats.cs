using Godot;

[GlobalClass] public partial class Stats : Resource {
    [Export] public int maxHp    = 0;
    [Export] public int hp       = 0;
    [Export] public int defense  = 0;
    [Export] public int strength = 0;

	[Signal] public delegate void ChangedEventHandler();

    public void Add(Stats stats) {
        maxHp = Mathf.Clamp(maxHp + stats.maxHp, 0, 999);
        hp = Mathf.Clamp(hp + stats.hp, 0, 999);
        defense = Mathf.Clamp(defense + stats.defense, 0, 999);
        strength = Mathf.Clamp(strength + stats.strength, 0, 999);

        EmitSignal(SignalName.Changed);
    }

    public Stats Diff(Stats stats) {
        Stats result = new Stats();
        result.maxHp = maxHp - stats.maxHp;
        result.hp = hp - stats.hp;
        result.defense = defense - stats.defense;
        result.strength = strength - stats.strength;
        return result;
    }
}


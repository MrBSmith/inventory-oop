using Godot;

[GlobalClass] public partial class Stats : Resource {
    [Export] public int maxHp    = 0;
    [Export] public int hp       = 0;
    [Export] public int defense  = 0;
    [Export] public int strength = 0;

    public void add(Stats stats) {
        maxHp += stats.maxHp;
        hp += stats.hp;
        defense += stats.defense;
        strength += stats.strength;
    }
}


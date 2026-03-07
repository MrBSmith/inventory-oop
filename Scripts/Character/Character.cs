[Flags] public enum DamageType {
    FIRE      = 1 << 0,
    POISON    = 1 << 1,
    LIGHTNING = 1 << 2,
};

public class Character {
    [Export] public Weapon : weapon;
    [Export] public Armor : armor;
    [Export] public Stats : stats;
}

public class Stats {
    [Export] public int max_hp = 99;
    [Export] public int hp = 99;
    [Export] public int defense = 10;
    [Export] public int force = 10;
}



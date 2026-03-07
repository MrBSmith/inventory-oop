using Godot;

abstract public class Equipment : Resource {
    [Export] CharacterStats : stats_change;
}

public class Weapon : Equipment {
    [Export] DamageType : damage_type_flag;
}

public class Armor : Equipment {
    [Export] DamageType : resistance_type_flag;
}

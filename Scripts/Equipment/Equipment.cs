using Godot;
using System;

[GlobalClass] public abstract partial class Equipment : Resource {
    [Export] public Stats stats;
    [Export] public Stats requirements;
    [Export] public String name;
    [Export] public Texture2D texture;
    [Export] public EquipmentSlotType slotTypeFlag;
}



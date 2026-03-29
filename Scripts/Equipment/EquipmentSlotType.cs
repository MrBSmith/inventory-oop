using System;

[Flags] public enum EquipmentSlotType {
    RightHand = 1 << 1,
    LeftHand  = 1 << 2,
    Torso     = 1 << 3,
    Head      = 1 << 4,
    Feet      = 1 << 5,
}

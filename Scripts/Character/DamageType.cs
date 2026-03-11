using System;

[Flags] public enum DamageType {
	Fire      = 1 << 0,
	Poison    = 1 << 1,
	Lightning = 1 << 2,
}

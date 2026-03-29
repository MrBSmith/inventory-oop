using Godot;

[GlobalClass] public partial class Stats : Resource {
    [Export] public int maxHp    = 0;
    [Export] public int hp       = 0;
    [Export] public int defense  = 0;
    [Export] public int strength = 0;

	[Signal] public delegate void ChangedEventHandler();

    public Stats Add(Stats stats, bool clamp = false) {
        Stats result = new Stats();
        var fields = typeof(Stats).GetFields();

        foreach (var field in fields) {
            int a = (int)field.GetValue(this);
            int b = (int)field.GetValue(stats);
            if (clamp == true) {
                field.SetValue(result, Mathf.Clamp(a + b, 0, 99));
            } else {
                field.SetValue(result, a + b);
            }
        }
        return result;
    }

    public Stats Substract(Stats stats, bool clamp = false) {
        Stats result = new Stats();
        var fields = typeof(Stats).GetFields();

        foreach (var field in fields) {
            int a = (int)field.GetValue(this);
            int b = (int)field.GetValue(stats);
            if (clamp == true) {
                field.SetValue(result, Mathf.Clamp(a - b, 0, 99));
            } else {
                field.SetValue(result, a - b);
            }
        }
        return result;
    }

    public bool meetsRequirments(Stats requirments) {
        var fields = typeof(Stats).GetFields();

        foreach (var field in fields) {
            int stat = (int)field.GetValue(this);
            int req = (int)field.GetValue(requirments);
            if (stat < req) {
                return false;
            }
        }
        return true;
    }
}


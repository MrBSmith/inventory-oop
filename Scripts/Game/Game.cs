using Godot;

[GlobalClass] public partial class Game : Node2D {
	[Export] private View view;
	[Export] private Backend backend;

	public override void _Ready() {
		view.Feed(backend.character, backend.inventory);
	}
}

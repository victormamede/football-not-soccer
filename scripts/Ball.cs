using Godot;

namespace Scripts;

public partial class Ball : RigidBody2D
{
	[Export] private float _distanceToPlayerFeet = 16.0f;

	public Player PlayerHolding
	{
		get => _playerHolding;
		set => SetPlayer(value);
	}

	private Player _playerHolding = null;

	public void SetPlayer(Player player)
	{
		_playerHolding = player;

		Freeze = player != null;

		// Update the balls position in the physics server
		// to avoid teleportation bugs
		PhysicsServer2D.BodySetState(
			GetRid(),
			PhysicsServer2D.BodyState.Transform,
			GlobalTransform
		);
	}

	public override void _Process(double delta)
	{
		if (_playerHolding == null) return;

		GlobalPosition =
			_playerHolding.GlobalPosition +
			_playerHolding.LookDirection * _distanceToPlayerFeet;
	}
}

using Godot;
using System.Collections.Generic;

namespace Scripts;

public partial class TeamManager : Node2D
{
	[Export] private Camera2D _camera;

	public readonly List<Player> Players = [];

	private Player _controlledPlayer = null;

	public override void _Ready()
	{
		foreach (Node node in GetChildren())
			if (node is Player player)
			{
				player.TeamManager = this;
				player.BallAcquired += ball => OnPlayerBallAcquired(player, ball);
				Players.Add(player);
			}

		ChangeControlledPlayer(Players[0]);
	}

	private void OnPlayerBallAcquired(Player player, Ball _ball)
	{
		ChangeControlledPlayer(player);
	}


	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("pass"))
			PassBall();
	}

	private void PassBall()
	{
		Player playerToPass = null;
		float _maxDot = -1.0f;

		foreach (Player player in Players)
		{
			if (player == _controlledPlayer) continue;

			Vector2 directionToPlayer = _controlledPlayer.GlobalPosition.DirectionTo(player.GlobalPosition);
			float dot = directionToPlayer.Dot(_controlledPlayer.LookDirection);
			if (dot > _maxDot)
			{
				_maxDot = dot;
				playerToPass = player;
			}
		}

		_controlledPlayer.CallDeferred(
			Player.MethodName.Shoot,
			_controlledPlayer.GlobalPosition.DirectionTo(playerToPass.GlobalPosition)
			);
	}


	public override void _Process(double delta)
	{
		if (_controlledPlayer == null) return;

		_camera.GlobalPosition = _controlledPlayer.GlobalPosition;

		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		_controlledPlayer.MoveDirection = direction;
	}

	private void ChangeControlledPlayer(Player player)
	{
		if (_controlledPlayer != null)
			_controlledPlayer.MoveDirection = Vector2.Zero;
		_controlledPlayer = player;
	}

}

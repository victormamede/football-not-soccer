using System;
using System.ComponentModel;
using System.Diagnostics;
using Godot;

namespace Scripts;

public partial class Player : CharacterBody2D
{
	[Signal] public delegate void BallAcquiredEventHandler(Ball ball);

	[Export] private float _speed = 300.0f;
	[Export] private float _acceleration = 30.0f;
	[Export] private float _shootForce = 30.0f;

	[ExportGroup("References")]
	[Export] private Area2D _ballDetector;

	[Export] private Timer _passTimer;

	private Ball _ball = null;
	public Vector2 MoveDirection { get; set; } = Vector2.Zero;
	public TeamManager TeamManager { get; set; } = null;
	public Vector2 LookDirection { get => Vector2.Right.Rotated(Rotation); }


	public override void _Ready()
	{
		_ballDetector.BodyEntered += OnBodyEntered;
		_passTimer.Timeout += OnPassTimerTimeout;
	}

	private void OnPassTimerTimeout()
	{
		_ballDetector.Monitoring = true;
	}

	private void OnBodyEntered(Node2D body)
	{
		GD.Print(body);
		if (body is Ball ball)
			CallDeferred(MethodName.HoldBall, ball);
	}

	public void HoldBall(Ball ball)
	{
		ball.PlayerHolding = this;
		EmitSignal(SignalName.BallAcquired, ball);
		_ball = ball;
	}

	public Ball ReleaseBall()
	{
		Debug.Assert(_ball != null);

		// After the ball is released, player shouldn't be able to
		// get it back for a few moments
		_ballDetector.Monitoring = false;
		_passTimer.Start();

		Ball ball = _ball;
		ball.LinearVelocity = Vector2.Zero;
		_ball = null;

		ball.PlayerHolding = null;
		return ball;
	}

	public void Shoot(Vector2 direction)
	{
		if (_ball == null) return;

		Ball ball = ReleaseBall();
		ball.ApplyImpulse(direction * _shootForce);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		velocity = Velocity.MoveToward(MoveDirection * _speed, _speed * _acceleration * (float)delta);

		if (velocity.LengthSquared() > 0.01f)
			Rotation = Mathf.Atan2(velocity.Y, velocity.X);

		Velocity = velocity;

		MoveAndSlide();
	}
}

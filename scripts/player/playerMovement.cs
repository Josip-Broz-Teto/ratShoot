using Godot;
using System;

public partial class playerMovement : CharacterBody3D
{
	[Export] private float _speed = 5f;
	private float _acceleration = 20f;
	private float _jumpHeight = 5f;

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		Vector3 direction = Vector3.Zero; // Początkowo (0,0,0)

		if (Input.IsActionPressed("move_foward"))
			direction += -GlobalBasis.Z; // Zmieniamy direction na podstawie obrotu postaci (zmienia się oś Y, to zmienia to gdzie jest przód)

		if (Input.IsActionPressed("move_back"))
			direction += GlobalBasis.Z;

		if (Input.IsActionPressed("move_left"))
			direction += -GlobalBasis.X;

		if (Input.IsActionPressed("move_right"))
			direction += GlobalBasis.X;

		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			Velocity = new Vector3(Velocity.X, _jumpHeight, Velocity.Y);
		}

		direction.Y = 0f;
		if (direction != Vector3.Zero)
			direction = direction.Normalized();

		Vector3 velocity = Velocity;

		velocity.X = direction.X * _speed;
		velocity.Z = direction.Z * _speed;

		if (!IsOnFloor())
			velocity += GetGravity() * dt;

		Velocity = velocity;
		MoveAndSlide();
	}
}

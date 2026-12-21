using Godot;
using System;

public partial class enemyBounce : RigidBody3D
{
	public override void _Ready()
	{
		ContactMonitor = true;
		BodyEntered += AddForce;
		MaxContactsReported = 8;
	}


	private void AddForce(Node body)
	{
		float random = (float)new Random().NextDouble() % 2f;
		LinearVelocity = new Vector3(random, 10f, random);
	}
}

using Godot;
using System;

public partial class enemyBounce : enemyBase
{
	public override void _Ready()
	{
		ContactMonitor = true;
		BodyEntered += AddForce;
		MaxContactsReported = 8;
		_id = GetInstanceId();
	}


	private void AddForce(Node body)
	{
		float random = (float)new Random().NextDouble() % 2f;
		LinearVelocity = new Vector3(random, 10f, random);
	}
}

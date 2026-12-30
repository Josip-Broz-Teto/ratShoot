using Godot;
using System;
using System.Collections.Generic;

public partial class enemyController : Node3D
{
	private List<RigidBody3D> _listOfEnemies = new List<RigidBody3D>();
	[Export] private PackedScene _bounceEnemy;

	private void SpawnEnemy(PackedScene _enemyToSpawn)
	{
		_listOfEnemies.Add(_bounceEnemy.Instantiate<RigidBody3D>());
		_listOfEnemies[_listOfEnemies.Count - 1].Transform = this.Transform;
		AddChild(_listOfEnemies[_listOfEnemies.Count - 1]);
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey key)
		{
			if (key.Keycode is Key.H)
			{
				SpawnEnemy(_bounceEnemy);
				GD.Print(_listOfEnemies);
			}
		}
	}
}

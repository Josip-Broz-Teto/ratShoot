using Godot;
using System;
using System.Collections.Generic;

public partial class enemyController : Node3D
{
	private List<enemyBase> _listOfEnemies = new();
	private events _events;

	[Export] private PackedScene _bounceEnemy;

	private void SpawnEnemy(PackedScene enemyToSpawn)
	{
		var enemy = enemyToSpawn.Instantiate<enemyBase>();
		enemy.Transform = this.Transform;
		AddChild(enemy);
		enemy.DieEnemy += OnEnemyDie;
		_listOfEnemies.Add(enemy);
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

	private void OnEnemyDie(ulong enemyId)
	{
		foreach (var enemy in _listOfEnemies)
		{
			GD.Print($"enemyId z funkcji: {enemyId} - enemyId z listy: {enemy.GetInstanceId()}");
			if (enemy.GetInstanceId() == enemyId)
			{
				RemoveChild(enemy);
				enemy.DieEnemy -= OnEnemyDie;
				_listOfEnemies.Remove(enemy);
				enemy.QueueFree();
				break;
			}
		}
	}
	public override void _Ready()
	{
		_events = GetNode<events>("/root/Events");
		_events.EnemyShot += OnEnemyDie;
	}
}

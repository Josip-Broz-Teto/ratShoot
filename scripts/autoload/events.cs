using Godot;
using System;

public partial class events : Node
{
	[Signal] public delegate void EnemyShotEventHandler(ulong enemyId);
}

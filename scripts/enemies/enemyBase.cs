using Godot;
using System;

public partial class enemyBase : RigidBody3D
{
    protected int _hp;
    protected ulong _id;

    [Signal] public delegate void DieEnemyEventHandler(ulong enemyId);

    public override void _Ready()
    {
        _id = GetInstanceId();
    }

    protected void TakeDamage()
    {
        _hp--;
        if (_hp < 1)
        {
            EmitSignal(SignalName.DieEnemy, _id);
        }
    }
}

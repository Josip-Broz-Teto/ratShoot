using Godot;
using System;
using Godot.Collections;

public partial class playerShoot : Camera3D
{
	[Export] private CharacterBody3D _player;
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.Pressed)
			{
				if (mouseButton.ButtonIndex == MouseButton.Left)
				{
					GD.Print(ShootRaycast(mouseButton));
				}
				else if(mouseButton.ButtonIndex == MouseButton.Right)
				{
					Fov = 30f;
					_player.GetNode<MeshInstance3D>("Model").SetVisible(false);
				}
			}
			else
			{
				if (mouseButton.ButtonIndex == MouseButton.Right)
				{
					_player.GetNode<MeshInstance3D>("Model").SetVisible(true);
					Fov = 75f;
				}
			}

		}
	}
	private Dictionary ShootRaycast(InputEventMouseButton mouseButton)
	{
		Vector3 from = this.ProjectRayOrigin(mouseButton.Position);
		Vector3 to = from + (-GlobalTransform.Basis.Z * 50f); // od do

		var spaceState = GetWorld3D().DirectSpaceState; // tutaj query robimy
		var query = PhysicsRayQueryParameters3D.Create(from, to);

		query.CollisionMask = 3; // z czym wejdź w interakcje
		query.Exclude = new Godot.Collections.Array<Rid> { _player.GetRid()};

		var result = spaceState.IntersectRay(query);

		return result;
	}

}

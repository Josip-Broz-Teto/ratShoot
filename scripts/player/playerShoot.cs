using Godot;
using System;

public partial class playerShoot : Node3D
{
	[Export] private CollisionShape3D _player;
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == MouseButton.Left)
			{
				Shoot();
			}
		}
	}

	private void Shoot()
	{
		Vector3 from = GlobalPosition;
		Vector3 to = from + (-GlobalTransform.Basis.Z * 50f); // od do

		var spaceState = GetWorld3D().DirectSpaceState; // tutaj query robimy
		var query = PhysicsRayQueryParameters3D.Create(from, to);

		query.CollisionMask = 3; // z czym wejdź w interakcje
		//query.Exclude = new Godot.Collections.Array<Rid> { new Rid(_player) };

		var result = spaceState.IntersectRay(query);
		if (result.Count > 0)
		{
			GD.Print($"Trafiono {(Node)result["collider"]} w {(Vector3)result["position"]}");
		}
	}

}

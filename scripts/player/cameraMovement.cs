using Godot;
using System;

public partial class cameraMovement : Node3D
{
	[Export] private Camera3D _cam;
	[Export] private float _sensivity = 0.005f;
	[Export] private Node3D _rootPlayer;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
		{
			// X to gora/dol, Y to lewo/prawo
			Rotation = new Vector3(
				Mathf.Clamp(Rotation.X - mouseMotion.Relative.Y * _sensivity, Mathf.DegToRad(-85f), Mathf.DegToRad(85f)),
				0,
				0);

			_rootPlayer.Rotation = new Vector3(
				_rootPlayer.Rotation.X,
				_rootPlayer.Rotation.Y - mouseMotion.Relative.X * _sensivity,
				_rootPlayer.Rotation.Z);
		}

		if (@event is InputEventKey eventKey)
		{
			if (eventKey.Keycode == Key.Escape)
			{
				Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
					? Input.MouseModeEnum.Visible
					: Input.MouseModeEnum.Captured;
			}
		}
	}
}

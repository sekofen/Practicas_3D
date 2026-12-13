using Godot;
using System;

public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	private Node3D _head;
	private Camera3D _camera;

	public override void _Ready()
	{
		_head = GetNode<Node3D>("Head");	
		_camera = _head.GetNode<Camera3D>("Camera3D");
	}

	public override void _UnhandledInput(InputEvent evento)
	{
		if(evento is InputEventMouseButton)
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}
		else if (evento.IsActionPressed("ui_cancel"))
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}

		if (Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			if (evento is InputEventMouseMotion mouseMotion)
			{
				_head.RotateY(-mouseMotion.Relative.X * 0.01f);
				_camera.RotateX(-mouseMotion.Relative.Y * 0.01f);
				Vector3 camR = _camera.Rotation;
				camR.X = Mathf.Clamp(camR.X, Mathf.DegToRad(-30), Mathf.DegToRad(30));
				_camera.Rotation = camR;

			}
		}
	}
	

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("salto") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		Vector2 inputDir = Input.GetVector("izquierda", "derecha", "adelante", "atras");
		Vector3 direction = (_head.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}

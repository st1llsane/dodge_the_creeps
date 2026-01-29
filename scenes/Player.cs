using Godot;
using System;

public partial class Player : Area2D
{
  [Export]
  public int Speed { get; set; } = 400;

  [Signal]
  public delegate void HitEventHandler();

  public Vector2 screenSize;
  private AnimatedSprite2D _playerSprite;
  private Vector2 _playerSize;

  public override void _Ready()
  {
    screenSize = GetViewportRect().Size;
    _playerSprite = GetNode<AnimatedSprite2D>("PlayerSprite");
    _playerSize = GetNode<CollisionShape2D>("PlayerCollision").Shape.GetRect().Size * new Vector2(2, 2);
    // Hide();
    Start(Vector2.Zero);
  }

  public override void _Process(double delta)
  {
    var velocity = Vector2.Zero;

    if (Input.IsActionPressed("move_right"))
    {
      velocity.X += 1;
    }
    if (Input.IsActionPressed("move_left"))
    {
      velocity.X -= 1;
    }
    if (Input.IsActionPressed("move_up"))
    {
      velocity.Y -= 1;
    }
    if (Input.IsActionPressed("move_down"))
    {
      velocity.Y += 1;
    }

    if (velocity.Length() > 0)
    {
      velocity = velocity.Normalized() * Speed;
      _playerSprite.Play();
    }
    else
    {
      _playerSprite.Stop();
    }

    Position += velocity * (float)delta;
    Position = Position.Clamp(
      Vector2.Zero + _playerSize / 2,
      screenSize - _playerSize / 2
      );

    _playerSprite.FlipV = velocity.Y > 0;

    if (velocity.X != 0)
    {
      _playerSprite.Animation = "walk";
      _playerSprite.FlipH = velocity.X < 0;
    }
    else if (velocity.Y != 0)
    {
      _playerSprite.Animation = "up";
    }
  }


  public void Start(Vector2 position)
  {
    Position = position;
    Show();
    GetNode<CollisionShape2D>("PlayerCollision").Disabled = false;
  }

  private void _OnBodyEntered(Node2D body)
  {
    Hide();
    EmitSignal(SignalName.Hit);
    GetNode<CollisionShape2D>("PlayerCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
  }
}

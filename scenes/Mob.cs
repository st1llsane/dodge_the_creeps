using Godot;

public partial class Mob : RigidBody2D
{
  public override void _Ready()
  {
    var mobAnimatedSprite = GetNode<AnimatedSprite2D>("MobSprite");
    string[] mobAnimations = mobAnimatedSprite.SpriteFrames.GetAnimationNames();
    mobAnimatedSprite.Play(mobAnimations[GD.Randi() % mobAnimations.Length]);
  }

  private void _OnScreenExited()
  {
    QueueFree();
  }
}

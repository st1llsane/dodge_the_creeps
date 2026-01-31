using Godot;

public partial class Game : Node
{
  [Export]
  public PackedScene MobScene { get; set; }

  private PathFollow2D _mobSpawnLocation;
  private int _score;

  public override void _Ready()
  {
    var startPosition = GetNode<Marker2D>("StartPosition");
    startPosition.Position = GetViewport().GetVisibleRect().GetCenter();

    _mobSpawnLocation = GetNode<PathFollow2D>("MobContainer/MobPath/MobSpawnLocation");
  }

  public override void _Process(double delta)
  {
    if (Input.IsActionJustPressed("close"))
    {
      GetTree().Quit();
    }
  }

  private void _NewGame()
  {
    _score = 0;

    var player = GetNode<Player>("Player");
    var startPosition = GetNode<Marker2D>("StartPosition");
    player.Start(position: startPosition.Position);

    GetNode<Timer>("StartTimer").Start();

    var hud = GetNode<HUD>("HUD");
    hud.UpdateScore(_score);
    hud.ShowMessage("Get Ready!");

    GetTree().CallGroup("mobs", Node.MethodName.QueueFree);
  }

  private void _OnStartTimerTimeout()
  {
    GetNode<Timer>("ScoreTimer").Start();
    GetNode<Timer>("MobContainer/MobTimer").Start();
    GetNode<AudioStreamPlayer2D>("Music").Play();
  }

  private void _OnScoreTimerTimeout()
  {
    _score += 1;
    GetNode<HUD>("HUD").UpdateScore(_score);
  }

  private void _OnMobTimerTimeout()
  {
    Mob mob = MobScene.Instantiate<Mob>();

    _mobSpawnLocation.ProgressRatio = GD.Randf();

    float direction = _mobSpawnLocation.Rotation + Mathf.Pi / 2;

    mob.Position = _mobSpawnLocation.Position;

    direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
    mob.Rotation = direction;

    var velocity = new Vector2(GD.RandRange(150, 350), 0);
    mob.LinearVelocity = velocity.Rotated(direction);

    AddChild(mob);
  }

  private void _GameOver()
  {
    GetNode<Timer>("ScoreTimer").Stop();
    GetNode<Timer>("MobContainer/MobTimer").Stop();

    GetNode<HUD>("HUD").ShowGameOver();

    GetNode<AudioStreamPlayer2D>("Music").Stop();
    GetNode<AudioStreamPlayer2D>("DeathSound").Play();
  }
}

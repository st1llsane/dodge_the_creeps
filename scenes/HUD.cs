using Godot;

public partial class HUD : CanvasLayer
{
  [Signal]
  private delegate void StartGanemEventHandler();


  async public void ShowGameOver()
  {
    ShowMessage("Game Over!");

    var messageTimer = GetNode<Timer>("MessageTimer");
    await ToSignal(messageTimer, Timer.SignalName.Timeout);

    var message = GetNode<Label>("Message");
    message.Text = "Dodge the Creeps!";
    message.Show();

    await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
    GetNode<Button>("StartButton").Show();
  }

  public void UpdateScore(int score)
  {
    GetNode<Label>("ScoreLabel").Text = score.ToString();
  }

  public void ShowMessage(string text)
  {
    var message = GetNode<Label>("Message");
    message.Text = text;
    message.Show();

    GetNode<Timer>("MessageTimer").Start();
  }

  private void _OnStartButtonPressed()
  {
    GetNode<Button>("StartButton").Hide();
    EmitSignal(SignalName.StartGanem);
  }

  private void _OnMessageTimerTimeout()
  {
    GetNode<Label>("Message").Hide();
  }
}

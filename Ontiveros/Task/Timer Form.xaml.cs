namespace Ontiveros.Task;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

public partial class Timer_Form : ContentPage
{
  private bool isRunning = false;
  public Timer_Form()
  {
    InitializeComponent();
  }
  private async void OnStartTimerClicked(object sender, EventArgs e)
  {
    if (isRunning) return; 

    if (!int.TryParse(SecondsEntry.Text?.Trim(), out int seconds) || seconds <= 0)
    {
      await DisplayAlert("Error", "Please enter a valid number of seconds.", "OK");
      return;
    }

    isRunning = true;
    TimerLabel.Text = $"Time remaining: {seconds}s";

    for (int i = seconds; i >= 0; i--)
    {
      TimerLabel.Text = $"Time remaining: {i}s";
      await Task.Delay(1000); 
    }

    await DisplayAlert("Time's up!", "Countdown completed.", "OK");
    isRunning = false;
  }
}

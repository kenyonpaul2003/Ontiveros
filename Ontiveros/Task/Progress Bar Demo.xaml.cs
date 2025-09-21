namespace Ontiveros.Task;
using System.Threading.Tasks;
public partial class Progress_Bar_Demo : ContentPage
{
  public Progress_Bar_Demo()
  {
    InitializeComponent();
  }

  private async void OnStartProgressClicked(object sender, EventArgs e)
  {
    demoProgressBar.Progress = 0;
    progressLabel.Text = "0%";

    int duration = 5000; 
    int steps = 100;
    int delay = duration / steps;

    for (int i = 1; i <= steps; i++)
    {
      demoProgressBar.Progress = i / (double)steps;
      progressLabel.Text = $"{i}%"; 
      await Task.Delay(delay); 
    }

    await DisplayAlert("Done!", "Progress completed.", "OK");
  }
}

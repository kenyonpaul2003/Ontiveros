namespace Ontiveros.Task;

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

    for (int i = 1; i <= 100; i++)
    {
      demoProgressBar.Progress = i / 100.0;
      progressLabel.Text = $"{i}%";
    }
  }
}
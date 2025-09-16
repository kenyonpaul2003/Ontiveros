namespace Ontiveros.Task;

public partial class Password_Strength_Checker : ContentPage
{
	public Password_Strength_Checker()
	{
		InitializeComponent();
	}

  private void OnPasswordChanged(object sender, TextChangedEventArgs e)
  {
    string password = e.NewTextValue ?? string.Empty;
    int score = CalculateStrength(password);

    // Update UI
    switch (score)
    {
      case 0:
      case 1:
        strengthBar.Progress = 0.33;
        strengthBar.ProgressColor = Colors.Red;
        strengthLabel.Text = "Weak";
        strengthLabel.TextColor = Colors.Red;
        break;

      case 2:
        strengthBar.Progress = 0.66;
        strengthBar.ProgressColor = Colors.Orange;
        strengthLabel.Text = "Medium";
        strengthLabel.TextColor = Colors.Orange;
        break;

      case 3:
      case 4:
        strengthBar.Progress = 1.0;
        strengthBar.ProgressColor = Colors.Green;
        strengthLabel.Text = "Strong";
        strengthLabel.TextColor = Colors.Green;
        break;
    }
  }

  private int CalculateStrength(string password)
  {
    int score = 0;

    if (password.Length >= 6) score++;                    // Length
    if (password.Any(char.IsUpper)) score++;              // Uppercase
    if (password.Any(char.IsDigit)) score++;              // Numbers
    if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++; // Special char

    return score;
  }
}
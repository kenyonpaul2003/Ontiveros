namespace Ontiveros.Task;

public partial class Simple_Quiz_Form : ContentPage
{
	public Simple_Quiz_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string selectedAnswer = null;

    if (option1.IsChecked) selectedAnswer = option1.Content.ToString();
    else if (option2.IsChecked) selectedAnswer = option2.Content.ToString();
    else if (option3.IsChecked) selectedAnswer = option3.Content.ToString();
    else if (option4.IsChecked) selectedAnswer = option4.Content.ToString();

    if (string.IsNullOrEmpty(selectedAnswer))
    {
      resultLabel.Text = "⚠️ Please select an answer.";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    if (selectedAnswer == "Manila")
    {
      resultLabel.Text = "✅ Correct! Manila is the capital.";
      resultLabel.TextColor = Colors.Green;
    }
    else
    {
      resultLabel.Text = "❌ Wrong! The correct answer is Manila.";
      resultLabel.TextColor = Colors.Red;
    }
  }
}
namespace Ontiveros.Task;

public partial class Feedback_Form : ContentPage
{
	public Feedback_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string name = nameEntry.Text;
    string email = emailEntry.Text;
    string feedback = feedbackEditor.Text;

    if (string.IsNullOrWhiteSpace(name) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(feedback))
    {
      resultLabel.Text = "⚠️ Please fill in all fields.";
      resultLabel.TextColor = Colors.Red;
    }
    else
    {
      resultLabel.Text = $"✅ Thank you, {name}! Your feedback has been submitted.";
      resultLabel.TextColor = Colors.Green;

      // Clear inputs after submit
      nameEntry.Text = "";
      emailEntry.Text = "";
      feedbackEditor.Text = "";
    }
  }
}
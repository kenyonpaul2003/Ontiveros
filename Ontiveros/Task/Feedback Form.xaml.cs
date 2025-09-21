using System.Text.RegularExpressions;
namespace Ontiveros.Task;
public partial class Feedback_Form : ContentPage
{
	public Feedback_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string name = nameEntry.Text?.Trim() ?? "";
    string email = emailEntry.Text?.Trim() ?? "";
    string feedback = feedbackEditor.Text?.Trim() ?? "";

    if (string.IsNullOrEmpty(name) ||
        string.IsNullOrEmpty(email) ||
        string.IsNullOrEmpty(feedback))
    {
      resultLabel.Text = "Please fill in all fields.";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    if (!IsValidEmail(email))
    {
      resultLabel.Text = "Please enter a valid email address.";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    resultLabel.Text = $"Thank you, {name}! Your feedback has been submitted.";
    resultLabel.TextColor = Colors.Green;

    nameEntry.Text = "";
    emailEntry.Text = "";
    feedbackEditor.Text = "";
  }
  private bool IsValidEmail(string email)
  {
    if (string.IsNullOrWhiteSpace(email))
      return false;

    try
    {
      return Regex.IsMatch(email,
          @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
          RegexOptions.IgnoreCase);
    }
    catch
    {
      return false;
    }
  }
}
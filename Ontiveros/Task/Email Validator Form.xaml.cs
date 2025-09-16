using System.Text.RegularExpressions;

namespace Ontiveros.Task;

public partial class Email_Validator_Form : ContentPage
{
	public Email_Validator_Form()
	{
		InitializeComponent();
	}
  private void OnValidateClicked(object sender, EventArgs e)
  {
    string email = emailEntry.Text;

    if (string.IsNullOrWhiteSpace(email))
    {
      resultLabel.Text = "Please enter an email address.";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    // Simple Email Regex
    string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    bool isValid = Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);

    if (isValid)
    {
      resultLabel.Text = "✅ Valid Email Address!";
      resultLabel.TextColor = Colors.Green;
    }
    else
    {
      resultLabel.Text = "❌ Invalid Email Address!";
      resultLabel.TextColor = Colors.Red;
    }
  }
}
using System.Text.RegularExpressions;

namespace Ontiveros.Task;
public partial class Registration_Form : ContentPage
{
	public Registration_Form()
	{
		InitializeComponent();
	}
  private void OnRegisterClicked(object sender, EventArgs e)
  {
    string name = nameEntry.Text?.Trim();
    string email = emailEntry.Text?.Trim();
    string password = passwordEntry.Text;
    string confirmPassword = confirmPasswordEntry.Text;

    // Basic validation
    if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
        string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
    {
      resultLabel.Text = "All fields are required!";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    // Email validation
    if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
    {
      resultLabel.Text = "Invalid email format!";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    // Password match
    if (password != confirmPassword)
    {
      resultLabel.Text = "Passwords do not match!";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    // Success
    resultLabel.Text = "✅ Registration Successful!";
    resultLabel.TextColor = Colors.LimeGreen;
  }
}
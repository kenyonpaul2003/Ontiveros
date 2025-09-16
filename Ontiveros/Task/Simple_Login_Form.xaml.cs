namespace Ontiveros.Task;

public partial class Simple_Login_Form : ContentPage
{
	public Simple_Login_Form()
	{
		InitializeComponent();
	}
  private void OnLoginClicked(object sender, EventArgs e)
  {
    string user = username.Text?.Trim() ?? string.Empty;
    string pass = password.Text?.Trim() ?? string.Empty;

    if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
    {
      resultLabel.Text = "⚠️ Please enter both username and password.";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    // Dummy credentials
    if (user == "admin" && pass == "1234")
    {
      resultLabel.Text = "✅ Login Successful!";
      resultLabel.TextColor = Colors.LimeGreen;
    }
    else
    {
      resultLabel.Text = "❌ Invalid username or password.";
      resultLabel.TextColor = Colors.OrangeRed;
    }
  }
}
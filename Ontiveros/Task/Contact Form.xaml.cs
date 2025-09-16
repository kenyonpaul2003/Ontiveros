namespace Ontiveros.Task;

public partial class Contact_Form : ContentPage
{
	public Contact_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string name = nameEntry.Text;
    string email = emailEntry.Text;
    string phone = phoneEntry.Text;
    string message = messageEditor.Text;

    if (string.IsNullOrWhiteSpace(name) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(message))
    {
      resultLabel.Text = "Please fill in all required fields.";
      resultLabel.TextColor = Colors.Red;
    }
    else
    {
      resultLabel.Text = $"Thank you, {name}! We received your message.";
      resultLabel.TextColor = Colors.Green;

      // Clear form after submit
      nameEntry.Text = "";
      emailEntry.Text = "";
      phoneEntry.Text = "";
      messageEditor.Text = "";
    }
  }
}
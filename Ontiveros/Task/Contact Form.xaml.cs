using System.Text.RegularExpressions;

namespace Ontiveros.Task;

public partial class Contact_Form : ContentPage
{
  public Contact_Form()
  {
    InitializeComponent();
  }

  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string name = nameEntry.Text?.Trim() ?? "";
    string email = emailEntry.Text?.Trim() ?? "";
    string phone = phoneEntry.Text?.Trim() ?? "";
    string message = messageEditor.Text?.Trim() ?? "";

    if (string.IsNullOrEmpty(name) ||
        string.IsNullOrEmpty(email) ||
        string.IsNullOrEmpty(message))
    {
      resultLabel.Text = "Please fill in all required fields.";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    if (!IsValidEmail(email))
    {
      resultLabel.Text = "Please enter a valid email address.";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^\+?\d+$"))
    {
      resultLabel.Text = "Please enter a valid phone number (digits only).";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    resultLabel.Text = $"Thank you, {name}! We received your message.";
    resultLabel.TextColor = Colors.Green;

    nameEntry.Text = "";
    emailEntry.Text = "";
    phoneEntry.Text = "";
    messageEditor.Text = "";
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
namespace Ontiveros.Task;

public partial class Checkbox_Form : ContentPage
{
	public Checkbox_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    string result = "You selected: ";

    if (readingCheck.IsChecked)
      result += "Reading ";
    if (sportsCheck.IsChecked)
      result += "Sports ";
    if (musicCheck.IsChecked)
      result += "Music ";

    if (result == "You selected: ")
      resultLabel.Text = "No hobbies selected.";
    else
      resultLabel.Text = result;
  }
}
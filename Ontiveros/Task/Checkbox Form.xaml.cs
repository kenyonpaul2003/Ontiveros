namespace Ontiveros.Task;

public partial class Checkbox_Form : ContentPage
{
	public Checkbox_Form()
	{
		InitializeComponent();
	}
  private void OnSubmitClicked(object sender, EventArgs e)
  {
    var selectedHobbies = new List<string>();

    if (readingCheck.IsChecked)
      selectedHobbies.Add("Reading");
    if (sportsCheck.IsChecked)
      selectedHobbies.Add("Sports");
    if (musicCheck.IsChecked)
      selectedHobbies.Add("Music");

    if (selectedHobbies.Count == 0)
    {
      resultLabel.Text = "No hobbies selected.";
      resultLabel.TextColor = Colors.Red;
    }
    else
    {
      resultLabel.Text = "You selected: " + string.Join(", ", selectedHobbies);
      resultLabel.TextColor = Colors.Green;
    }
  }

}
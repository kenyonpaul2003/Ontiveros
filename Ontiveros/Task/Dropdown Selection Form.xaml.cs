namespace Ontiveros.Task;

public partial class Dropdown_Selection_Form : ContentPage
{
	public Dropdown_Selection_Form()
	{
		InitializeComponent();
	}
  private void OnConfirmClicked(object sender, EventArgs e)
  {
    if (fruitPicker.SelectedIndex != -1)
    {
      string selectedFruit = fruitPicker.SelectedItem.ToString();
      resultLabel.Text = $"You selected: {selectedFruit}";
    }
    else
    {
      resultLabel.Text = "Please select a fruit first.";
      resultLabel.TextColor = Colors.Red;
    }
  }
}
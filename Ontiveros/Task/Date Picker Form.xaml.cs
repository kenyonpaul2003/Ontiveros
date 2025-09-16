namespace Ontiveros.Task;

public partial class Date_Picker_Form : ContentPage
{
  public Date_Picker_Form()
  {
    InitializeComponent();
    // Set default date to today
    datePicker.Date = DateTime.Now;
  }

  private void OnConfirmDateClicked(object sender, EventArgs e)
  {
    DateTime selectedDate = datePicker.Date;
    resultLabel.Text = $"You selected: {selectedDate:MMMM dd, yyyy}";
  }
}
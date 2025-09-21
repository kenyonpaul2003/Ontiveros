using System.Globalization;
namespace Ontiveros.Task;
public partial class Currency_Input_Masking_Form : ContentPage
{
  bool isUpdating = false;

  public Currency_Input_Masking_Form()
	{
		InitializeComponent();
	}
  private void OnCurrencyTextChanged(object sender, TextChangedEventArgs e)
  {
    if (isUpdating) return;

    var entry = (Entry)sender;
    string newText = e.NewTextValue;

    string digits = new string(newText.Where(char.IsDigit).ToArray());

    if (string.IsNullOrEmpty(digits))
    {
      entry.Text = string.Empty;
      return;
    }

    if (long.TryParse(digits, out long value))
    {
      isUpdating = true;

      decimal number = value / 100m;

      // Format as US currency
      entry.Text = string.Format(
          System.Globalization.CultureInfo.GetCultureInfo("en-US"),
          "{0:C}", number);
      isUpdating = false;
    }
  }
}
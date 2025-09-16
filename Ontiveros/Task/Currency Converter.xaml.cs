namespace Ontiveros.Task;

public partial class Currency_Converter : ContentPage
{
	public Currency_Converter()
	{
		InitializeComponent();
	}
  private void OnConvertClicked(object sender, EventArgs e)
  {
    if (double.TryParse(amountEntry.Text, out double amount) && currencyPicker.SelectedIndex != -1)
    {
      double result = 0;
      string selected = currencyPicker.SelectedItem?.ToString() ?? string.Empty;

      switch (selected)
      {
        case "USD to PHP":
          result = amount * 56.0; // Example rate
          break;
        case "EUR to PHP":
          result = amount * 60.0; // Example rate
          break;
        case "JPY to PHP":
          result = amount * 0.38; // Example rate
          break;
      }

      resultLabel.Text = $"{amount} {selected} = {result:F2} PHP";
    }
    else
    {
      resultLabel.Text = "Please enter an amount and select a currency.";
      resultLabel.TextColor = Colors.Red;
    }
  }
}
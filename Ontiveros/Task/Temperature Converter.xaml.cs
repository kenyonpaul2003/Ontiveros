namespace Ontiveros.Task;

public partial class Temperature_Converter : ContentPage
{
	public Temperature_Converter()
	{
		InitializeComponent();
	}
  private void OnConvertClicked(object sender, EventArgs e)
  {
    if (!double.TryParse(tempEntry.Text, out double temp))
    {
      resultLabel.Text = "⚠️ Enter a valid number.";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    if (fromPicker.SelectedIndex == -1 || toPicker.SelectedIndex == -1)
    {
      resultLabel.Text = "⚠️ Select both units.";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    string fromUnit = fromPicker.SelectedItem.ToString();
    string toUnit = toPicker.SelectedItem.ToString();
    double converted = temp;

    if (fromUnit == toUnit)
    {
      converted = temp;
    }
    else if (fromUnit == "Celsius" && toUnit == "Fahrenheit")
    {
      converted = (temp * 9 / 5) + 32;
    }
    else if (fromUnit == "Fahrenheit" && toUnit == "Celsius")
    {
      converted = (temp - 32) * 5 / 9;
    }

    resultLabel.Text = $"{temp}° {fromUnit} = {converted:F2}° {toUnit}";
    resultLabel.TextColor = Colors.Green;
  }
}
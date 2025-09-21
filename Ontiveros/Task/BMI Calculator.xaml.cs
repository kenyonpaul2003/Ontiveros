namespace Ontiveros.Task;

public partial class BMI_Calculator : ContentPage
{
	public BMI_Calculator()
	{
    InitializeComponent();
	}
  private void OnCalculateBMIClicked(object sender, EventArgs e)
  {
    string weightText = weightEntry.Text?.Trim() ?? "";
    string heightText = heightEntry.Text?.Trim() ?? "";

    if (string.IsNullOrEmpty(weightText) || string.IsNullOrEmpty(heightText))
    {
      resultLabel.Text = "Please enter both weight and height!";
      resultLabel.TextColor = Colors.Red;
      return;
    }

    if (double.TryParse(weightText, out double weight) &&
        double.TryParse(heightText, out double height) &&
        height > 0)
    {
      double heightInMeters = height / 100.0; // convert cm to meters
      double bmi = weight / (heightInMeters * heightInMeters);
      string category;

      if (bmi < 18.5)
        category = "Underweight";
      else if (bmi < 24.9)
        category = "Normal weight";
      else if (bmi < 29.9)
        category = "Overweight";
      else
        category = "Obese";

      resultLabel.Text = $"Your BMI is {bmi:F2} ({category})";
      resultLabel.TextColor = Colors.Green;
    }
    else
    {
      resultLabel.Text = "Please enter valid numeric values!";
      resultLabel.TextColor = Colors.Red;
    }
  }

}
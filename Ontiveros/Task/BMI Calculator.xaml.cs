namespace Ontiveros.Task;

public partial class BMI_Calculator : ContentPage
{
	public BMI_Calculator()
	{
		InitializeComponent();
	}
  private void OnCalculateBMIClicked(object sender, EventArgs e)
  {
    if (double.TryParse(weightEntry.Text, out double weight) &&
        double.TryParse(heightEntry.Text, out double height) &&
        height > 0)
    {
      double bmi = weight / (height * height);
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
    }
    else
    {
      resultLabel.Text = "Please enter valid numbers!";
    }
  }
}
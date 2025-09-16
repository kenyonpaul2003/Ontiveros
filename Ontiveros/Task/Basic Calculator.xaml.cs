namespace Ontiveros.Task;

public partial class Basic_Calculator : ContentPage
{
  public Basic_Calculator()
  {
    InitializeComponent();
  }
  private bool TryGetNumbers(out double num1, out double num2)
  {
    bool isNum1Valid = double.TryParse(firstNumberEntry.Text, out num1);
    bool isNum2Valid = double.TryParse(secondNumberEntry.Text, out num2);

    if (!isNum1Valid || !isNum2Valid)
    {
      resultLabel.Text = "⚠️ Please enter valid numbers!";
      resultLabel.TextColor = Colors.OrangeRed;
      return false;
    }

    return true;
  }

  private void OnAddClicked(object sender, EventArgs e)
  {
    if (TryGetNumbers(out double num1, out double num2))
    {
      double result = num1 + num2;
      resultLabel.Text = $"Result: {result}";
      resultLabel.TextColor = Colors.DarkBlue;
    }
  }

  private void OnSubtractClicked(object sender, EventArgs e)
  {
    if (TryGetNumbers(out double num1, out double num2))
    {
      double result = num1 - num2;
      resultLabel.Text = $"Result: {result}";
      resultLabel.TextColor = Colors.DarkBlue;
    }
  }

  private void OnMultiplyClicked(object sender, EventArgs e)
  {
    if (TryGetNumbers(out double num1, out double num2))
    {
      double result = num1 * num2;
      resultLabel.Text = $"Result: {result}";
      resultLabel.TextColor = Colors.DarkBlue;
    }
  }

  private void OnDivideClicked(object sender, EventArgs e)
  {
    if (TryGetNumbers(out double num1, out double num2))
    {
      if (num2 == 0)
      {
        resultLabel.Text = "❌ Cannot divide by zero!";
        resultLabel.TextColor = Colors.Red;
        return;
      }

      double result = num1 / num2;
      resultLabel.Text = $"Result: {result}";
      resultLabel.TextColor = Colors.DarkBlue;
    }
  }
}
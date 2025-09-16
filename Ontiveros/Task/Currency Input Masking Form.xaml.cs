using System.Globalization;

namespace Ontiveros.Task;

public partial class Currency_Input_Masking_Form : ContentPage
{
  bool isEditing = false;

  public Currency_Input_Masking_Form()
	{
		InitializeComponent();
	}
  private void OnCurrencyTextChanged(object sender, TextChangedEventArgs e)
  {
    if (isEditing) return;
    var entry = sender as Entry;
    if (entry == null) return;

    isEditing = true;

    // Extract digits only from the current text
    string digitsOnly = new string((e.NewTextValue ?? "")
        .Where(char.IsDigit)
        .ToArray());

    // Determine integer part: if the current text already contains a decimal separator,
    // the digitsOnly string will include the two decimal digits (00). Remove them.
    var decimalSep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
    bool hasDecimalSeparator = (e.NewTextValue ?? "").Contains(decimalSep);

    string integerDigits;
    if (string.IsNullOrEmpty(digitsOnly))
    {
      integerDigits = "0";
    }
    else if (hasDecimalSeparator && digitsOnly.Length > 2)
    {
      // digitsOnly = <integerPart> + "00"  => drop the last two digits
      integerDigits = digitsOnly.Substring(0, digitsOnly.Length - 2);
      if (string.IsNullOrEmpty(integerDigits)) integerDigits = "0";
    }
    else
    {
      // If no decimal separator yet, treat all digits as integer part
      integerDigits = digitsOnly;
    }

    if (!decimal.TryParse(integerDigits, out decimal integerValue))
    {
      integerValue = 0m;
    }

    // Format integer part (grouping according to culture) and append ".00" (or culture decimal sep)
    string formattedInteger = string.Format(CultureInfo.CurrentCulture, "{0:N0}", integerValue);
    string formatted = $"{formattedInteger}{decimalSep}00";

    entry.Text = formatted;
    resultLabel.Text = $"Formatted: {entry.Text}";

    // Put caret right before the decimal separator so new digits go into the integer part
    int caretPos = formatted.IndexOf(decimalSep, StringComparison.Ordinal);
    if (caretPos < 0) caretPos = Math.Max(0, formatted.Length - 3);

    // Setting cursor on UI thread is more reliable across platforms
    Device.BeginInvokeOnMainThread(() =>
    {
      try
      {
        entry.CursorPosition = caretPos;
        entry.SelectionLength = 0;
      }
      catch
      {
        // ignore if platform doesn't support (safe fallback)
      }
    });

    isEditing = false;
  }
}
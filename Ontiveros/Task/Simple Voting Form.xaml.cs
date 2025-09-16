namespace Ontiveros.Task;

public partial class Simple_Voting_Form : ContentPage
{
  // Vote counters
  private int csharpVotes = 0;
  private int javaVotes = 0;
  private int pythonVotes = 0;
  private int jsVotes = 0;

  public Simple_Voting_Form()
  {
    InitializeComponent();
  }

  private void OnVoteClicked(object sender, EventArgs e)
  {
    if (optionCSharp.IsChecked) csharpVotes++;
    else if (optionJava.IsChecked) javaVotes++;
    else if (optionPython.IsChecked) pythonVotes++;
    else if (optionJS.IsChecked) jsVotes++;
    else
    {
      resultLabel.Text = "⚠️ Please select an option before voting.";
      resultLabel.TextColor = Colors.OrangeRed;
      return;
    }

    resultLabel.Text =
        $"📊 Results:\n" +
        $"C#: {csharpVotes}\n" +
        $"Java: {javaVotes}\n" +
        $"Python: {pythonVotes}\n" +
        $"JavaScript: {jsVotes}";

    resultLabel.TextColor = Colors.Black;
  }
}
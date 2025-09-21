using System.Collections.ObjectModel;

namespace Ontiveros.Task;

public partial class Simple_Chat_Interface : ContentPage
{
  private ObservableCollection<string> messages = new ObservableCollection<string>();
  public Simple_Chat_Interface()
  {
    InitializeComponent();
    MessagesList.ItemsSource = messages;
  }
  private void OnSendClicked(object sender, EventArgs e)
  {
    string message = MessageEntry.Text?.Trim() ?? "";

    if (!string.IsNullOrEmpty(message))
    {
      messages.Add(message); 
      MessageEntry.Text = ""; 
      MessagesList.ScrollTo(messages[messages.Count - 1], ScrollToPosition.End, true); 
    }
  }
}
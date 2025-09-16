using System.Collections.ObjectModel;

namespace Ontiveros.Task;

public partial class Simple_Chat_Interface : ContentPage
{
  public ObservableCollection<ChatMessage> Messages { get; set; }

  public Simple_Chat_Interface()
  {
    InitializeComponent();
    Messages = new ObservableCollection<ChatMessage>();
    BindingContext = this;
  }

  private void OnSendClicked(object sender, EventArgs e)
  {
    var text = messageEntry.Text?.Trim();
    if (!string.IsNullOrEmpty(text))
    {
      Messages.Add(new ChatMessage
      {
        Text = text,
        BubbleColor = Colors.SteelBlue,
        Alignment = LayoutOptions.End
      });

      messageEntry.Text = string.Empty;

      // Example bot reply
      Messages.Add(new ChatMessage
      {
        Text = "You said: " + text,
        BubbleColor = Colors.Gray,
        Alignment = LayoutOptions.Start
      });
    }
  }

    public class ChatMessage
    {
      public string Text { get; set; }
      public Color BubbleColor { get; set; }
      public LayoutOptions Alignment { get; set; }
    }
}
using System.Collections.ObjectModel;

namespace Ontiveros.Task;

public partial class To_Do_List_Form : ContentPage
{
  public ObservableCollection<TaskItem> Tasks { get; set; }

  public To_Do_List_Form()
  {
    InitializeComponent();
    Tasks = new ObservableCollection<TaskItem>();
    tasksCollection.ItemsSource = Tasks;
  }

  private void OnAddTaskClicked(object sender, EventArgs e)
  {
    string text = taskEntry.Text?.Trim();
    if (!string.IsNullOrEmpty(text))
    {
      Tasks.Add(new TaskItem { Text = text });
      taskEntry.Text = string.Empty;
    }
  }

  private void OnCompleteTaskClicked(object sender, EventArgs e)
  {
    var button = sender as Button;
    var task = button?.CommandParameter as TaskItem;
    if (task != null)
    {
      task.IsCompleted = !task.IsCompleted;
    }
  }

  private async void OnDeleteTaskClicked(object sender, EventArgs e)
  {
    var button = sender as Button;
    var task = button?.CommandParameter as TaskItem;

    if (task != null)
    {
      bool confirm = await DisplayAlert(
          "Delete Task",
          $"Are you sure you want to delete?",
          "Yes",
          "No"
      );

      if (confirm)
      {
        Tasks.Remove(task);
      }
    }
  }
  public class TaskItem : BindableObject
    {
      private bool isCompleted;

      public string Text { get; set; }
      public bool IsCompleted
      {
        get => isCompleted;
        set
        {
          isCompleted = value;
          OnPropertyChanged();
        }
      }
    }
}

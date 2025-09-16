namespace Ontiveros.Task;

public partial class Image_Selector_Form : ContentPage
{
	public Image_Selector_Form()
	{
		InitializeComponent();
	}
  private async void OnPickImageClicked(object sender, EventArgs e)
  {
    try
    {
      var result = await FilePicker.PickAsync(new PickOptions
      {
        PickerTitle = "Select an image",
        FileTypes = FilePickerFileType.Images
      });

      if (result != null)
      {
        var stream = await result.OpenReadAsync();
        selectedImage.Source = ImageSource.FromStream(() => stream);
        resultLabel.Text = $"Selected: {result.FileName}";
        resultLabel.TextColor = Colors.Green;
      }
      else
      {
        resultLabel.Text = "No image selected.";
        resultLabel.TextColor = Colors.Red;
      }
    }
    catch (Exception ex)
    {
      resultLabel.Text = $"Error: {ex.Message}";
      resultLabel.TextColor = Colors.Red;
    }
  }
}
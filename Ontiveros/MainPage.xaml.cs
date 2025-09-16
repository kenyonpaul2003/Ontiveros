using Ontiveros.Task;
namespace Ontiveros
{
  public partial class MainPage : ContentPage
  {

    public MainPage()
    {
      InitializeComponent();
    }

    private async void OnLoginFormClicked(object sender, EventArgs e)
      => await Navigation.PushAsync(new Simple_Login_Form());

    private async void OnRegistrationFormClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Registration_Form());

    private async void OnCalculatorClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Basic_Calculator());

    private async void OnTempConverterClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Temperature_Converter());

    private async void OnContactFormClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Contact_Form());

    private async void OnTodoListClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new To_Do_List_Form());

    private async void OnQuizClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Simple_Quiz_Form());

    private async void OnBMICalculatorClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new BMI_Calculator());

    private async void OnFeedbackClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Feedback_Form());

    private async void OnEmailValidatorClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Email_Validator_Form());

    private async void OnPasswordStrengthClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Password_Strength_Checker());

    private async void OnDatePickerClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Date_Picker_Form());

    private async void OnDropdownClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Dropdown_Selection_Form());

    private async void OnCurrencyConverterClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Currency_Converter());

    private async void OnChatClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Simple_Chat_Interface());

    private async void OnTimerClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Timer_Form());

    private async void OnImageSelectorClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Image_Selector_Form());

    private async void OnCheckboxFormClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Checkbox_Form());

    private async void OnProgressBarClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Progress_Bar_Demo());

    private async void OnVotingClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Simple_Voting_Form());

    private async void OnCurrencyMaskingClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new Currency_Input_Masking_Form());
  }

}

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Ontiveros.Task
{
    public partial class Timer_Form : ContentPage
    {
        private CancellationTokenSource _cts;

        public Timer_Form()
        {
            InitializeComponent();
        }

        private async void OnStartTimerClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(secondsEntry.Text, out int seconds) || seconds <= 0)
            {
                timerLabel.Text = "⚠️ Enter a valid number!";
                timerLabel.TextColor = Colors.OrangeRed;
                return;
            }

            // Cancel any existing timer before starting a new one
            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            timerLabel.TextColor = Colors.Black;

            try
            {
                while (seconds > 0 && !_cts.Token.IsCancellationRequested)
                {
                    timerLabel.Text = TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
                    timerLabel.TextColor = Colors.White;

                    await System.Threading.Tasks.Task.Delay(1000, _cts.Token); // ✅ Fixed
                    seconds--;
                }

                if (!_cts.Token.IsCancellationRequested)
                {
                    timerLabel.Text = "⏰ Time's up!";
                    timerLabel.TextColor = Colors.Red;
                }
            }
            catch (TaskCanceledException)
            {
                // Timer was stopped
                timerLabel.Text = "⏹ Timer stopped";
                timerLabel.TextColor = Colors.Gray;
            }
        }

        private void OnStopTimerClicked(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }
    }
}

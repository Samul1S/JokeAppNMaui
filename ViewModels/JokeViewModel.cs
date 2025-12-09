using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using LMA.Interfaces;
using LMA.Models;

namespace LMA.ViewModels
{
    public class JokeViewModel : INotifyPropertyChanged
    {
        private readonly IJokeService _jokeService;

        private string _jokeText = "Ladataan päivän vitsi...";

        public string JokeText
        {
            get => _jokeText;
            set
            {
                if (_jokeText != value)
                {
                    _jokeText = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand LoadJokeCommand { get; }

        public JokeViewModel(IJokeService jokeService)
        {
            _jokeService = jokeService;

            // Nappi UI:ssa kutsuu tätä
            LoadJokeCommand = new Command(async () => await LoadJokeAsync());
        }

        public async Task LoadJokeAsync()
        {
            try
            {
                var jokes = await _jokeService.GetJokesAsync();
                var joke = jokes.FirstOrDefault();

                if (joke != null)
                {
                    JokeText = joke.ToString();
                }
                else
                {
                    JokeText = "Ei löytynyt vitsiä.";
                }
            }
            catch (Exception ex)
            {
                JokeText = $"Virhe ladattaessa vitsiä: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

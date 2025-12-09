using LMA.Interfaces;
using LMA.Models;
using System.Text.Json;

namespace LMA.Services
{
    public class JokeService : IJokeService
    {
        private readonly HttpClient _httpClient;

        private const string Url =
            "https://v2.jokeapi.dev/joke/Programming?blacklistFlags=nsfw,religious,political,racist,sexist,explicit&amount=1";

        public JokeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Joke>> GetJokesAsync()
        {
            var json = await _httpClient.GetStringAsync(Url);

            var jokes = new List<Joke>();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            string type = root.GetProperty("type").GetString()!;

            if (type == "single")
            {
                jokes.Add(new SingleJoke
                {
                    Type = type,
                    Content = root.GetProperty("joke").GetString()!
                });
            }
            else if (type == "twopart")
            {
                jokes.Add(new TwoPartJoke
                {
                    Type = type,
                    Setup = root.GetProperty("setup").GetString()!,
                    Delivery = root.GetProperty("delivery").GetString()!
                });
            }

            return jokes;
        }
    }
}

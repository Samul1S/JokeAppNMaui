using LMA.Models;

namespace LMA.Interfaces
{
    public interface IJokeService
    {
        Task<List<Joke>> GetJokesAsync();
    }
}

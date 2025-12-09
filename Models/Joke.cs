namespace LMA.Models
{
    public abstract class Joke
    {
        public string Type { get; set; } = "";

        public abstract override string ToString();
    }
}


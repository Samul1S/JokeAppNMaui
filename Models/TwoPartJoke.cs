namespace LMA.Models
{
    public class TwoPartJoke : Joke
    {
        public string Setup { get; set; } = "";
        public string Delivery { get; set; } = "";

        public override string ToString()
        {
            return $"{Setup}\n→ {Delivery}";
        }
    }
}

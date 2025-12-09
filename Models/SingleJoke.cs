namespace LMA.Models
{
    public class SingleJoke : Joke
    {
        public string Content { get; set; } = "";

        public override string ToString()
        {
            return Content;
        }
    }
}

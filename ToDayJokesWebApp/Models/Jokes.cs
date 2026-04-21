using System.ComponentModel.DataAnnotations.Schema;

namespace ToDayJokesWebApp.Models
{
    public class Jokes
    {
        public int Id { get; set; }

        public string JokeQuestion { get; set; }

        public string JokeAnswer { get; set; }

        public int Likes { get; set; } = 0;



        [NotMapped]

        public string Profile { get; set; }
        

        public List<Comment> Comments { get; set; } = new List<Comment>();

        public Jokes()
        {
        }
    }
}
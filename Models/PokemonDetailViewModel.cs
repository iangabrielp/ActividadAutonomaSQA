namespace WebApplication2.Models
{
    public class PokemonDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public int BaseExperience { get; set; }
        public List<string> Types { get; set; } = new();
        public List<string> Abilities { get; set; } = new();
        public string CryUrl { get; set; } = "";
    }
}

using System.Net.Http;
using System.Text.Json;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public class PokeService
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "https://pokeapi.co/api/v2/pokemon/";

        public PokeService(HttpClient http)
        {
            _http = http;
        }

        public async Task<PokemonViewModel?> GetPokemonAsync(string idOrName)
        {
            if (string.IsNullOrWhiteSpace(idOrName)) return null;

            var resp = await _http.GetStringAsync(BaseUrl + idOrName.ToLower());
            var json = JsonDocument.Parse(resp);

            return new PokemonViewModel
            {
                Id = json.RootElement.GetProperty("id").GetInt32(),
                Name = json.RootElement.GetProperty("name").GetString() ?? "",
                ImageUrl = json.RootElement
                               .GetProperty("sprites")
                               .GetProperty("front_default")
                               .GetString() ?? ""
            };
        }

        public async Task<List<PokemonViewModel>> GetPokemonsAsync(int offset = 0, int limit = 20)
        {
            var url = $"{BaseUrl}?offset={offset}&limit={limit}";
            var resp = await _http.GetStringAsync(url);
            var json = JsonDocument.Parse(resp);

            var list = new List<PokemonViewModel>();

            foreach (var item in json.RootElement.GetProperty("results").EnumerateArray())
            {
                var name = item.GetProperty("name").GetString() ?? "";

                var detailResp = await _http.GetStringAsync(item.GetProperty("url").GetString() ?? "");
                var detailJson = JsonDocument.Parse(detailResp);

                list.Add(new PokemonViewModel
                {
                    Id = detailJson.RootElement.GetProperty("id").GetInt32(),
                    Name = name,
                    ImageUrl = detailJson.RootElement
                                         .GetProperty("sprites")
                                         .GetProperty("front_default")
                                         .GetString() ?? ""
                });
            }

            return list;
        }

        public async Task<PokemonDetailViewModel?> GetPokemonDetailAsync(int id)
        {
            var resp = await _http.GetStringAsync(BaseUrl + id);
            var json = JsonDocument.Parse(resp);

            var detail = new PokemonDetailViewModel
            {
                Id = json.RootElement.GetProperty("id").GetInt32(),
                Name = json.RootElement.GetProperty("name").GetString() ?? "",
                ImageUrl = json.RootElement
                               .GetProperty("sprites")
                               .GetProperty("front_default")
                               .GetString() ?? "",
                BaseExperience = json.RootElement.GetProperty("base_experience").GetInt32(),
                CryUrl = json.RootElement
                              .GetProperty("cries")
                              .GetProperty("latest")
                              .GetString() ?? ""
            };

            foreach (var ab in json.RootElement.GetProperty("abilities").EnumerateArray())
            {
                var abilityName = ab.GetProperty("ability").GetProperty("name").GetString() ?? "";
                detail.Abilities.Add(abilityName);
            }

        
            foreach (var tp in json.RootElement.GetProperty("types").EnumerateArray())
            {
                var typeName = tp.GetProperty("type").GetProperty("name").GetString() ?? "";
                detail.Types.Add(typeName);
            }

            return detail;
        }
    }
}

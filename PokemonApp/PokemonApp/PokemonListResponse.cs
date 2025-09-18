using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace PokemonApp
{
    public class PokemonListResponse
    {
        [JsonPropertyName("results")]
        public List<PokemonItem> Results { get; set; }
    }

    public class PokemonItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        public int Id
        {
            get
            {
                if (string.IsNullOrEmpty(Url)) return -1;
                var parts = Url.TrimEnd('/').Split('/');
                if (int.TryParse(parts.Last(), out var id)) return id;
                return -1;
            }
        }

        public string DisplayName => Id > 0 ? $"{Id} - {Name}" : Name;

        public override string ToString() => DisplayName;
    }
}

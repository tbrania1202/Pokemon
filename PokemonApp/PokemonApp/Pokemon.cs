using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace PokemonApp
{
    public class Pokemon
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("sprites")]
        public Sprites Sprites { get; set; }

        [JsonPropertyName("types")]
        public List<PokemonTypeEntry> Types { get; set; }

        [JsonPropertyName("abilities")]
        public List<PokemonAbilityEntry> Abilities { get; set; }

        [JsonPropertyName("evolutions")]
        public List<Evolution> Evolutions { get; set; }

        [JsonPropertyName("stats")]
        public List<PokemonStatEntry> Stats { get; set; }

        public int CurrentHP { get; set; }

        public string DisplayName => $"{Id} - {Name}";

        // Właściwości pomocnicze do łatwego dostępu
        public int HP => Stats.FirstOrDefault(s => s.Stat.Name == "hp")?.BaseStat ?? 0;
        public int Attack => Stats.FirstOrDefault(s => s.Stat.Name == "attack")?.BaseStat ?? 0;
        public int Defense => Stats.FirstOrDefault(s => s.Stat.Name == "defense")?.BaseStat ?? 0;
        public int SpecialAttack => Stats.FirstOrDefault(s => s.Stat.Name == "special-attack")?.BaseStat ?? 0;
        public int SpecialDefense => Stats.FirstOrDefault(s => s.Stat.Name == "special-defense")?.BaseStat ?? 0;
        public int Speed => Stats.FirstOrDefault(s => s.Stat.Name == "speed")?.BaseStat ?? 0;
    }

    public class PokemonStatEntry
    {
        [JsonPropertyName("base_stat")]
        public int BaseStat { get; set; }

        [JsonPropertyName("stat")]
        public StatInfo Stat { get; set; }
    }

    public class StatInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }


    public class Sprites
    {
        [JsonPropertyName("front_default")]
        public string FrontDefault { get; set; }
    }

    public class PokemonTypeEntry
    {
        [JsonPropertyName("type")]
        public Type Type { get; set; }
    }

    public class PokemonAbilityEntry
    {
        [JsonPropertyName("ability")]
        public NamedApiResource Ability { get; set; }
    }

    public class NamedApiResource
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }

    public class PokemonSpeciesResponse
    {
        [JsonPropertyName("evolution_chain")]
        public EvolutionChainLink Evolution_Chain { get; set; }
    }

    public class EvolutionChainLink
    {
        public string Url { get; set; }
    }

    public class EvolutionChainResponse
    {
        public ChainLink Chain { get; set; }
    }

    public class ChainLink
    {
        public Species Species { get; set; }

        [JsonPropertyName("evolves_to")]
        public List<ChainLink> Evolves_To { get; set; }
    }

    public class Species
    {
        public string Name { get; set; }
    }

    public class Evolution
    {
        public string FromPokemon { get; set; }
        public string ToPokemon { get; set; }
    }

    public class Type
    {
        public string Name { get; set; }
        public List<Pokemon> Pokemons { get; set; } = new();
        public DamageRelations DamageRelations { get; set; }
    }

    public class DamageRelations
    {
        public List<string> DoubleDamageFrom { get; set; } = new();
        public List<string> DoubleDamageTo { get; set; } = new();
        public List<string> HalfDamageFrom { get; set; } = new();
        public List<string> HalfDamageTo { get; set; } = new();
        public List<string> NoDamageFrom { get; set; } = new();
        public List<string> NoDamageTo { get; set; } = new();
    }

    public class TypeApiResponse
    {
        public string Name { get; set; }
        public DamageRelationsApi Damage_Relations { get; set; }
        public List<PokemonEntry> Pokemon { get; set; }
    }

    public class DamageRelationsApi
    {
        public List<TypeName> Double_Damage_From { get; set; }
        public List<TypeName> Double_Damage_To { get; set; }
        public List<TypeName> Half_Damage_From { get; set; }
        public List<TypeName> Half_Damage_To { get; set; }
        public List<TypeName> No_Damage_From { get; set; }
        public List<TypeName> No_Damage_To { get; set; }
    }

    public class TypeName { public string Name { get; set; } }
    public class PokemonEntry { public PokemonRef Pokemon { get; set; } }
    public class PokemonRef { public string Name { get; set; } }

}

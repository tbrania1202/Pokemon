using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Json;

namespace PokemonApp
{
    public partial class PokemonDetailsForm : Form
    {
        private readonly string _pokemonName;
        private static readonly HttpClient _httpClient = new HttpClient();

        public PokemonDetailsForm(string pokemonName)
        {
            InitializeComponent();
            _pokemonName = pokemonName;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadPokemonDetailsAsync();
        }

        private async Task LoadPokemonDetailsAsync()
        {
            try
            {
                var url = $"https://pokeapi.co/api/v2/pokemon/{_pokemonName}";
                var details = await _httpClient.GetFromJsonAsync<Pokemon>(url);

                if (details == null) return;

                lblName.Text = $"{details.Id} - {details.Name.ToUpper()}";

                // Sprite
                if (!string.IsNullOrEmpty(details.Sprites.FrontDefault))
                {
                    var imgStream = await _httpClient.GetStreamAsync(details.Sprites.FrontDefault);
                    picSprite.Image = System.Drawing.Image.FromStream(imgStream);
                }

                // Typy
                listBoxTypes.DataSource = details.Types
                    .Select(t => t.Type.Name)
                    .ToList();

                // Umiejętności – pierwsze 5
                listBoxAbilities.DataSource = details.Abilities
                    .Take(5)
                    .Select(a => a.Ability.Name)
                    .ToList();

                // Ewolucje
                var speciesUrl = $"https://pokeapi.co/api/v2/pokemon-species/{details.Name}";
                var species = await _httpClient.GetFromJsonAsync<PokemonSpeciesResponse>(speciesUrl);

                if (species?.Evolution_Chain?.Url != null)
                {
                    var evoChain = await _httpClient.GetFromJsonAsync<EvolutionChainResponse>(species.Evolution_Chain.Url);

                    if (evoChain?.Chain != null)
                    {
                        var pathList = BuildEvolutionPathFrom(evoChain.Chain, details.Name);
                        lblEvolutions.Text = $"Ewolucje: {string.Join(" -> ", pathList)}";
                    }
                    else
                    {
                        lblEvolutions.Text = "Ewolucje: brak danych";
                    }
                }
                else
                {
                    lblEvolutions.Text = "Ewolucje: brak danych";
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Brak internetu lub błąd sieci: " + ex.Message);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Przekroczono czas oczekiwania na odpowiedź z serwera.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nieoczekiwany błąd: " + ex.Message);
            }
        }

        private List<string> BuildEvolutionPathFrom(ChainLink link, string currentName)
        {
            // Znajdź w drzewie węzeł odpowiadający currentName
            ChainLink startNode = FindChainNode(link, currentName);
            if (startNode == null) return new List<string>();

            // Buduj ścieżkę od znalezionego węzła
            return BuildPathDown(startNode);
        }

        // Rekurencyjna funkcja do budowania ścieżki w dół od danego węzła
        private List<string> BuildPathDown(ChainLink link)
        {
            var result = new List<string> { link.Species.Name };

            if (link.Evolves_To != null && link.Evolves_To.Count > 0)
            {
                // bierzemy pierwszą ścieżkę ewolucji
                var nextPath = BuildPathDown(link.Evolves_To[0]);
                result.AddRange(nextPath);
            }
            return result;
        }

        // Funkcja do znalezienia węzła o podanej nazwie w drzewie
        private ChainLink FindChainNode(ChainLink link, string name)
        {
            if (link.Species.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                return link;

            if (link.Evolves_To != null)
            {
                foreach (var next in link.Evolves_To)
                {
                    var found = FindChainNode(next, name);
                    if (found != null) return found;
                }
            }
            return null;
        }

        public static async Task<Type?> GetTypeDetailsAsync(string typeName)
        {
            try
            {
                var url = $"https://pokeapi.co/api/v2/type/{typeName}";
                var response = await _httpClient.GetFromJsonAsync<TypeApiResponse>(url);

                if (response == null) return null;

                var type = new Type
                {
                    Name = response.Name,
                    DamageRelations = new DamageRelations
                    {
                        DoubleDamageFrom = response.Damage_Relations.Double_Damage_From.Select(t => t.Name).ToList(),
                        DoubleDamageTo = response.Damage_Relations.Double_Damage_To.Select(t => t.Name).ToList(),
                        HalfDamageFrom = response.Damage_Relations.Half_Damage_From.Select(t => t.Name).ToList(),
                        HalfDamageTo = response.Damage_Relations.Half_Damage_To.Select(t => t.Name).ToList(),
                        NoDamageFrom = response.Damage_Relations.No_Damage_From.Select(t => t.Name).ToList(),
                        NoDamageTo = response.Damage_Relations.No_Damage_To.Select(t => t.Name).ToList()
                    },
                    Pokemons = response.Pokemon.Select(p => new Pokemon
                    {
                        Name = p.Pokemon.Name,
                        Id = 0
                    }).ToList()
                };

                return type;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Brak internetu lub błąd sieci: " + ex.Message);
                return null;
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Przekroczono czas oczekiwania na odpowiedź z serwera.");
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nieoczekiwany błąd: " + ex.Message);
                return null;
            }
        }

        private async void btnTypeDetails_Click(object sender, EventArgs e)
        {
            if (listBoxTypes.SelectedItem is string selectedType)
            {
                try
                {
                    var typeDetails = await GetTypeDetailsAsync(selectedType);

                    if (typeDetails != null)
                    {
                        var form = new TypeDetailsForm(typeDetails);
                        form.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Nie udało się pobrać szczegółów typu.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd pobierania typu: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Wybierz typ z listy przed kliknięciem przycisku.");
            }
        }
    }
}

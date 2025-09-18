using System.Net.Http;
using System.Net.Http.Json;
using System;
using System.Threading.Tasks;

namespace PokemonApp
{
    public partial class MainForm : Form
    {

        private List<Pokemon> _pokemons; // lista pierwszych 20 Pokémonów

        public MainForm()
        {
            InitializeComponent();
            listBoxPokemons.DoubleClick += listBoxPokemons_DoubleClick;
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            btnLoad.Enabled = false;
            progressBarLoading.Visible = true;

            try
            {
                using var client = new HttpClient();

                // 1. pobierz listê nazw/URL
                var response = await client.GetFromJsonAsync<PokemonListResponse>(
                    "https://pokeapi.co/api/v2/pokemon?limit=20");

                if (response != null)
                {
                    // 2. przygotuj listê zadañ do pobrania szczegó³ów
                    var tasks = response.Results.Select(async item =>
                    {
                        return await client.GetFromJsonAsync<Pokemon>(
                            $"https://pokeapi.co/api/v2/pokemon/{item.Name}");
                    });

                    // 3. poczekaj a¿ wszystkie siê zakoñcz¹ równolegle
                    var detailsArray = await Task.WhenAll(tasks);

                    // 4. przefiltruj null-e
                    _pokemons = detailsArray.Where(p => p != null).ToList();

                    // 5. ustaw Ÿród³o danych ListBox
                    listBoxPokemons.DataSource = _pokemons;
                    listBoxPokemons.DisplayMember = "DisplayName";
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Brak internetu lub b³¹d sieci: " + ex.Message);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Przekroczono czas oczekiwania na odpowiedŸ z serwera.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("B³¹d pobierania: " + ex.Message);
            }
            finally
            {
                btnLoad.Enabled = true;
                progressBarLoading.Visible = false;
            }
        }

        private void listBoxPokemons_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPokemons.SelectedItem is Pokemon selectedPokemon)
            {
                var detailsForm = new PokemonDetailsForm(selectedPokemon.Name);
                detailsForm.ShowDialog();
            }
        }

        private void btnBattle_Click(object sender, EventArgs e)
        {
            if (_pokemons == null || !_pokemons.Any())
            {
                MessageBox.Show("Najpierw pobierz Pokémony!");
                return;
            }

            var battleForm = new BattleForm(_pokemons);
            battleForm.ShowDialog();
        }
    }
}

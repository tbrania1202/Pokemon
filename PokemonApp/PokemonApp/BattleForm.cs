using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PokemonApp
{
    public partial class BattleForm : Form
    {
        private readonly List<Pokemon> _allPokemons;
        private int currentHP1;
        private int currentHP2;
        private CancellationTokenSource _cancellationTokenSource;

        public BattleForm(List<Pokemon> allPokemons)
        {
            InitializeComponent();
            _allPokemons = allPokemons;

            listBoxPokemon1.DataSource = _allPokemons.ToList(); // kopia
            listBoxPokemon1.DisplayMember = "DisplayName"; // DisplayName = "Id - Name"

            listBoxPokemon2.DataSource = _allPokemons.ToList();
            listBoxPokemon2.DisplayMember = "DisplayName";

            listBoxPokemon1.DoubleClick += listBoxPokemon1_DoubleClick;
            listBoxPokemon2.DoubleClick += listBoxPokemon2_DoubleClick;
        }

        private void listBoxPokemon1_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPokemon1.SelectedItem is Pokemon selectedPokemon)
            {
                txtSelectedPokemon1.Text = selectedPokemon.Name;
            }
        }

        private void listBoxPokemon2_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPokemon2.SelectedItem is Pokemon selectedPokemon)
            {
                txtSelectedPokemon2.Text = selectedPokemon.Name;
            }
        }

        private async void btnStartBattle_Click(object sender, EventArgs e)
        {
            // pobierz nazwy wybrane z textboxów
            string name1 = txtSelectedPokemon1.Text;
            string name2 = txtSelectedPokemon2.Text;

            if (string.IsNullOrWhiteSpace(name1) || string.IsNullOrWhiteSpace(name2))
            {
                MessageBox.Show("Wybierz dwa Pokemony przed rozpoczęciem walki!");
                return;
            }

            if (name1.Equals(name2, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Musisz wybrać dwa różne Pokémony!");
                return;
            }

            btnStartBattle.Enabled = false;

            // pobierz szczegóły z API, żeby mieć pełne statystyki
            var pokemon1 = await GetPokemonDetailsAsync(name1);
            var pokemon2 = await GetPokemonDetailsAsync(name2);

            // Dla pierwszego Pokemona
            var attackerTasks = pokemon1.Types
                .Where(t => t.Type != null)
                .Select(t => PokemonDetailsForm.GetTypeDetailsAsync(t.Type.Name))
                .ToList();

            // Czekamy na wszystkie taski
            var attackerResults = await Task.WhenAll(attackerTasks);

            // Filtrujemy null-e
            var attackerTypes = attackerResults.Where(t => t != null).ToList();

            // Dla drugiego Pokemona
            var defenderTasks = pokemon2.Types
                .Where(t => t.Type != null)
                .Select(t => PokemonDetailsForm.GetTypeDetailsAsync(t.Type.Name))
                .ToList();

            var defenderResults = await Task.WhenAll(defenderTasks);
            var defenderTypes = defenderResults.Where(t => t != null).ToList();

            // Oblicz modyfikator obrażeń
            double damageModifier1 = CalculateDamageModifier(attackerTypes, defenderTypes);
            double damageModifier2 = CalculateDamageModifier(defenderTypes, attackerTypes);

            // ustaw bazowe HP
            currentHP1 = pokemon1.HP;
            currentHP2 = pokemon2.HP;
            pbHP1.Maximum = currentHP1;
            pbHP1.Value = currentHP1;
            lblHP1.Text = $"HP: {currentHP1}/{pokemon1.HP}";

            pbHP2.Maximum = currentHP2;
            pbHP2.Value = currentHP2;
            lblHP2.Text = $"HP: {currentHP2}/{pokemon2.HP}";

            pbHP1.Visible = true;
            pbHP2.Visible = true;
            lblHP1.Visible = true;
            lblHP2.Visible = true;
            txtBattleLog.Visible = true;
            btnNewBattle.Visible = true;

            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            // rozpocznij symulację walki
            await SimulateBattleAsync(pokemon1, pokemon2, token, damageModifier1, damageModifier2);
        }

        private async Task<Pokemon> GetPokemonDetailsAsync(string name)
        {
            try
            {
                using var client = new HttpClient();
                var url = $"https://pokeapi.co/api/v2/pokemon/{name}";
                return await client.GetFromJsonAsync<Pokemon>(url);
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

        private async Task SimulateBattleAsync(Pokemon p1, Pokemon p2, CancellationToken token, double damageModifier1, double damageModifier2)
        {
            try
            {
                txtBattleLog.Clear();
                // ustal kolejność według Speed
                bool p1First = p1.Speed >= p2.Speed;

                // max 10 tur
                for (int turn = 1; turn <= 10; turn++)
                {
                    token.ThrowIfCancellationRequested();
                    if (p1First)
                    {
                        DoAttack(p1, ref currentHP1, p2, ref currentHP2, turn, damageModifier1);
                        if (currentHP2 <= 0) break;

                        DoAttack(p2, ref currentHP2, p1, ref currentHP1, turn, damageModifier2);
                        if (currentHP1 <= 0) break;
                    }
                    else
                    {
                        DoAttack(p2, ref currentHP2, p1, ref currentHP1, turn, damageModifier2);
                        if (currentHP1 <= 0) break;

                        DoAttack(p1, ref currentHP1, p2, ref currentHP2, turn, damageModifier1);
                        if (currentHP2 <= 0) break;
                    }

                    // mały delay, żeby UI nie zamarzło i log był widoczny stopniowo
                    await Task.Delay(1000, token);
                }

                // zwycięzca
                string result;
                if (currentHP1 <= 0 && currentHP2 <= 0) result = "Remis!";
                else if (currentHP1 <= 0) result = $"{p2.Name} wygrał!";
                else if (currentHP2 <= 0) result = $"{p1.Name} wygrał!";
                else
                {
                    // obaj przeżyli 10 tur -> porównujemy pozostałe HP
                    if (currentHP1 > currentHP2) result = $"{p1.Name} wygrał!";
                    else if (currentHP2 > currentHP1) result = $"{p2.Name} wygrał!";
                    else result = "Remis (równe HP)!";
                }
                txtBattleLog.AppendText(Environment.NewLine + $"{result}");
            }
            catch (TaskCanceledException)
            {
                // walka została przerwana – kończymy metodę bez błędu
                txtBattleLog.AppendText("\r\nWalka została przerwana przez użytkownika.\r\n");
            }
        }

        private void DoAttack(Pokemon attacker, ref int attackerHP,
                      Pokemon defender, ref int defenderHP, int turn, double multiplier)
        {
            // podstawowy damage
            double baseDamage = attacker.Attack * 0.5;

            // odejmij obronę
            double damage = baseDamage * multiplier - defender.Defense / 2.0;
            if (damage < 1) damage = 1; // min dmg

            // losowy modyfikator 50–100%
            Random rnd = new Random();
            damage *= rnd.Next(50, 101) / 100.0;

            int dmg = (int)Math.Round(damage);

            defenderHP -= dmg;
            if (defenderHP < 0) defenderHP = 0;

            // update UI
            if (defender.Name == txtSelectedPokemon1.Text)
            {
                pbHP1.Value = defenderHP;
                lblHP1.Text = $"HP: {defenderHP}/{defender.HP}";
            }
            else
            {
                pbHP2.Value = defenderHP;
                lblHP2.Text = $"HP: {defenderHP}/{defender.HP}";
            }

            txtBattleLog.AppendText(Environment.NewLine +
                $"Tura {turn}: {attacker.Name} atakuje {defender.Name} za {dmg} dmg! (HP {defender.Name}: {defenderHP})");
        }

        private double CalculateDamageModifier(List<Type> attackerTypes, List<Type> defenderTypes)
        {
            double modifier = 1.0;
            try
            {
                foreach (var atk in attackerTypes)
                {
                    foreach (var def in defenderTypes)
                    {
                        // x2 obrażeń
                        if (atk.DamageRelations.DoubleDamageTo.Contains(def.Name)) modifier = 2.0;
                        // x0.5 obrażeń
                        if (atk.DamageRelations.HalfDamageTo.Contains(def.Name)) modifier = 0.5;
                        // x0 obrażeń
                        if (atk.DamageRelations.NoDamageTo.Contains(def.Name)) modifier = 0.0;
                    }
                }
            }
            catch
            {
                Debug.WriteLine("Mofyfikator = 1.0");
            }
            return modifier;
        }

        private void btnNewBattle_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel(); // przerywa aktualną walkę
            btnNewBattle.Visible = false;
            btnStartBattle.Enabled = true;
        }


    }
}

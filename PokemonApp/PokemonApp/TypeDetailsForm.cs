using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PokemonApp
{
    public partial class TypeDetailsForm : Form
    {
        private readonly Type _type;

        public TypeDetailsForm(Type type)
        {
            InitializeComponent();
            _type = type;
            this.Load += TypeDetailsForm_Load;
        }

        private void TypeDetailsForm_Load(object sender, EventArgs e)
        {
            lblTypeName.Text = $"Typ: {_type.Name}";

            listBoxTheSameTypePokemons.DataSource = _type.Pokemons.Select(p => p.Name).ToList();

            txtDamageRelations.Text =
                $"2x od: {string.Join(", ", _type.DamageRelations.DoubleDamageFrom)}\r\n" +
                $"2x do: {string.Join(", ", _type.DamageRelations.DoubleDamageTo)}\r\n" +
                $"0.5x od: {string.Join(", ", _type.DamageRelations.HalfDamageFrom)}\r\n" +
                $"0.5x do: {string.Join(", ", _type.DamageRelations.HalfDamageTo)}\r\n" +
                $"0x od: {string.Join(", ", _type.DamageRelations.NoDamageFrom)}\r\n" +
                $"0x do: {string.Join(", ", _type.DamageRelations.NoDamageTo)}";
        }
    }
}

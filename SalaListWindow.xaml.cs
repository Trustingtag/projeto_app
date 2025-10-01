using System.Windows;
using projeto_app.Data;
using projeto_app.Models;
using System.Linq;

namespace projeto_app
{
    public partial class SalaListWindow : Window
    {
        private BancoContext _context = new BancoContext();

        public SalaListWindow()
        {
            InitializeComponent();
            LoadSalas();
        }

        private void LoadSalas()
        {
            dataGrid.ItemsSource = _context.Salas.ToList();
        }

        private void BtnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            var sala = new SalaModels
            {
                Sala_Num = txtSalaNum.Text
            };
            _context.Salas.Add(sala);
            _context.SaveChanges();
            LoadSalas();
        }
    }
}
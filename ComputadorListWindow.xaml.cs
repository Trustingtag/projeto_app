using System.Windows;
using projeto_app.Data;
using projeto_app.Models;
using System.Linq;

namespace projeto_app
{
    public partial class ComputadorListWindow : Window
    {
        private BancoContext _context = new BancoContext();

        public ComputadorListWindow()
        {
            InitializeComponent();
            LoadComputadores();
        }

        private void LoadComputadores()
        {
            dataGrid.ItemsSource = _context.Computadores.ToList();
        }

        private void BtnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            var computador = new ComputadorModels
            {
                Nome = txtNome.Text,
                SalaModelsID = int.TryParse(txtSalaId.Text, out int salaId) ? salaId : 0,
                DataPostagem = System.DateTime.Now
            };
            _context.Computadores.Add(computador);
            _context.SaveChanges();
            LoadComputadores();
        }
    }
}
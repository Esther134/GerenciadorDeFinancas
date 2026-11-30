using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gerenciador_De_Finanças
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Transacao.Transacao1> _transacoes = new ObservableCollection<Transacao.Transacao1>();
        private readonly CultureInfo _cultura = new CultureInfo("pt-BR");

        public MainWindow()
        {
            InitializeComponent();

            dgTransacoes.ItemsSource = _transacoes;
            dpData.SelectedDate = DateTime.Today;
        }

        private void BtnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarCampos(out decimal valor))
                return;

            var novaTransacao = new Transacao.Transacao1
            {
                Descricao = txtDescricao.Text.Trim(),
                Valor = valor,
                Tipo = cbTipo.Text,
                Categoria = cbCategoria.Text,
                Data = dpData.SelectedDate ?? DateTime.Today
            };

            _transacoes.Add(novaTransacao);
            AtualizarResumo();
            LimparCampos();
        }

        private void dgTransacoes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTransacoes.SelectedItem is Transacao.Transacao1 selecionada)
            {
                txtDescricao.Text = selecionada.Descricao;
                txtValor.Text = selecionada.Valor.ToString("N2", _cultura);
                cbTipo.Text = selecionada.Tipo;
                cbCategoria.Text = selecionada.Categoria;
                dpData.SelectedDate = selecionada.Data;
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgTransacoes.SelectedItem is Transacao.Transacao1 selecionada)
            {
                if (!ValidarCampos(out decimal valor))
                    return;
                selecionada.Descricao = txtDescricao.Text.Trim();
                selecionada.Valor = valor;
                selecionada.Tipo = cbTipo.Text;
                selecionada.Categoria = cbCategoria.Text;
                selecionada.Data = dpData.SelectedDate ?? DateTime.Today;

                //força a atualização da DataGrid
                dgTransacoes.Items.Refresh();
                AtualizarResumo();
                LimparCampos();
            }
        }

        private void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (dgTransacoes.SelectedItem is not Transacao.Transacao1 selecionada)
            {
                MessageBox.Show("Selecione uma transação na tabela para excluir.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir '{selecionada.Descricao}'?",
                "Confirmar exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacao == MessageBoxResult.Yes)
            {
                _transacoes.Remove(selecionada);
                AtualizarResumo();
                LimparCampos();
            }
        }

        private void AtualizarResumo()
        {
            decimal totalEntradas = _transacoes
                .Where(t => t.Tipo == "Entrada")
                .Sum(t => t.Valor);

            decimal totalSaidas = _transacoes
                .Where(t => t.Tipo == "Saída")
                .Sum(t => t.Valor);

            decimal saldo = totalEntradas - totalSaidas;

            txtEntradas.Text = totalEntradas.ToString("C2", _cultura);
            txtSaidas.Text = totalSaidas.ToString("C2", _cultura);
            txtSaldo.Text = saldo.ToString("C2", _cultura);

            txtSaldo.Foreground = saldo < 0
                ? new SolidColorBrush(Color.FromRgb(159, 18, 57))
                : new SolidColorBrush(Color.FromRgb(88, 28, 135));
        }

        private bool ValidarCampos(out decimal valor)
        {
            valor = 0;

            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show("Preencha a descrição da transição.", "Campo obrigátorio", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDescricao.Focus();
                return false;
            }

            if(!decimal.TryParse(txtValor.Text, NumberStyles.Number, _cultura, out valor) || valor <= 0)
            {
                MessageBox.Show("Digite um valor numérico válido maior que zero (ex: 45,90).", "Valor inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtValor.Focus();
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            txtDescricao.Clear();
            txtValor.Clear();
            cbTipo.SelectedIndex = 0;
            cbCategoria.SelectedIndex = 0;
            dpData.SelectedDate = DateTime.Today;
            dgTransacoes.SelectedItem = null;
            txtDescricao.Focus();
        }
    }
}
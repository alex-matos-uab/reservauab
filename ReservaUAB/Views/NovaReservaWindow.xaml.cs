using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ReservaUAB.Servicos;

namespace ReservaUAB.Views;

public partial class NovaReservaWindow : Window
{
    private readonly DateTime _dataInicio;
    private readonly ServicoRecorrencia _servico = new();

    public string Nome => TxtNome.Text.Trim();
    public string Finalidade => TxtFinalidade.Text.Trim();

    // AQUI: Pega o texto do item selecionado no ComboBox
    public string Atendente => (CmbAtendente.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

    public bool Recorrente => ChkRecorrente.IsChecked.GetValueOrDefault();

    public int TotalSemanas
    {
        get
        {
            if (CmbSemanas.SelectedItem is ComboBoxItem item && int.TryParse(item.Content?.ToString(), out var n))
                return n;
            return 1;
        }
    }

    public List<DateTime> Datas => Recorrente ? _servico.CalcularDatas(_dataInicio, TotalSemanas) : new List<DateTime> { _dataInicio };

    public NovaReservaWindow(DateTime data, string nomeTurno)
    {
        InitializeComponent();
        _dataInicio = data;
        TxtCabecalho.Text = $"{nomeTurno} — {data:dd/MM/yyyy}";
        Loaded += (_, _) => TxtNome.Focus();
        ChkRecorrente.IsChecked = false;
    }

    private void ChkRecorrente_Changed(object sender, RoutedEventArgs e) => AtualizarPreview();
    private void CmbSemanas_SelectionChanged(object sender, SelectionChangedEventArgs e) => AtualizarPreview();

    private void AtualizarPreview()
    {
        if (ChkRecorrente.IsChecked != true)
        {
            PainelRecorrencia.Visibility = Visibility.Collapsed;
            return;
        }
        PainelRecorrencia.Visibility = Visibility.Visible;
        var datas = _servico.CalcularDatas(_dataInicio, TotalSemanas);
        if (datas.Count == 0)
        {
            TxtPreview.Text = "Nenhuma data válida.";
            return;
        }
        var lista = string.Join(", ", datas.Select(d => d.ToString("dd/MM")));
        var truncado = datas.Count < TotalSemanas;
        var fim = _servico.FimSemestre(_dataInicio);
        var extra = truncado ? $"\n⚠ Parou no fim do semestre ({fim:dd/MM/yyyy})." : "";
        TxtPreview.Text = $"{datas.Count} reserva(s): {lista}{extra}";
    }

    private void BtnSalvar_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNome.Text))
        {
            MessageBox.Show("Informe o nome do solicitante.", "Campo obrigatório", MessageBoxButton.OK, MessageBoxImage.Warning);
            TxtNome.Focus();
            return;
        }
        if (Recorrente && Datas.Count == 0)
        {
            MessageBox.Show("Não há datas válidas para reservar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }

    private void BtnCancelar_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
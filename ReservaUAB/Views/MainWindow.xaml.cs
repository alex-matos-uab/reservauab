using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ReservaUAB.Dados;
using ReservaUAB.Modelos;

namespace ReservaUAB.Views;

public partial class MainWindow : Window
{
    private readonly ReservaRepositorio _repo = new();
    private DateTime _dataAtual = DateTime.Today;
    private static readonly string[] NomesTurnos = { "Matutino", "Vespertino", "Noturno" };

    // Variável para evitar loop infinito ao atualizar o calendário
    private bool _atualizandoData = false;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            _repo.GarantirBanco();
            Carregar();
        };
    }

    private void Carregar()
    {
        // Atualiza o calendário visual sem disparar o evento de mudança novamente
        _atualizandoData = true;
        Calendario.SelectedDate = _dataAtual;
        _atualizandoData = false;

        TxtData.Text = _dataAtual.ToString("dddd, dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR"));

        var reservas = _repo.ListarPorData(_dataAtual.ToString("yyyy-MM-dd"));
        var itens = new List<TurnoItem>();

        for (int i = 0; i < 3; i++)
        {
            itens.Add(new TurnoItem
            {
                Numero = i,
                NomeTurno = NomesTurnos[i],
                Reserva = reservas.FirstOrDefault(r => r.Turno == i),
                Encerrado = TurnoEncerrado(i)
            });
        }

        ListaTurnos.ItemsSource = itens;
        TxtModo.Text = $"{reservas.Count} reserva(s) · {_dataAtual:dd/MM/yyyy}";
    }

    private bool TurnoEncerrado(int turno)
    {
        if (_dataAtual.Date < DateTime.Today) return true;
        if (_dataAtual.Date > DateTime.Today) return false;

        var hora = DateTime.Now.Hour;
        return turno switch
        {
            0 => hora >= 12,   // matutino encerra ao meio-dia
            1 => hora >= 18,   // vespertino encerra às 18h
            _ => hora >= 22    // noturno encerra às 22h
        };
    }

    // --- Eventos dos Botões de Navegação ---

    private void BtnAnterior_Click(object sender, RoutedEventArgs e)
    {
        _dataAtual = _dataAtual.AddDays(-1);
        Carregar();
    }

    private void BtnProximo_Click(object sender, RoutedEventArgs e)
    {
        _dataAtual = _dataAtual.AddDays(1);
        Carregar();
    }

    private void BtnHoje_Click(object sender, RoutedEventArgs e)
    {
        _dataAtual = DateTime.Today;
        Carregar();
    }

    // --- Evento do Calendário ---

    private void Calendario_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_atualizandoData) return;

        if (Calendario.SelectedDate.HasValue)
        {
            _dataAtual = Calendario.SelectedDate.Value;
            Carregar();
        }
    }

    // --- Evento de Clique no Cartão de Turno ---

    private void Cartao_Click(object sender, MouseButtonEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not TurnoItem item) return;

        // Se o turno já tem reserva, pergunta se quer cancelar
        if (item.Reserva != null)
        {
            var resposta = MessageBox.Show(
                $"Cancelar a reserva de {item.Reserva.Nome} no turno {item.NomeTurno}?",
                "Confirmar cancelamento", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resposta == MessageBoxResult.Yes)
            {
                _repo.Apagar(item.Reserva.Id);
                Carregar();
            }
            return;
        }

        // Se o turno já encerrou, não faz nada
        if (item.Encerrado) return;

        // Abre a janela de nova reserva
        var janela = new NovaReservaWindow(_dataAtual, item.NomeTurno) { Owner = this };
        if (janela.ShowDialog() != true) return;

        var datas = janela.Datas;
        var grupoId = datas.Count > 1 ? Guid.NewGuid().ToString() : null;

        var reservas = datas.Select(d => new Reserva
        {
            Data = d.ToString("yyyy-MM-dd"),
            Turno = item.Numero,
            Nome = janela.Nome,
            Finalidade = janela.Finalidade,
            Atendente = janela.Atendente,
            GrupoId = grupoId,
            Recorrente = datas.Count > 1,
            CriadoEm = DateTime.Now.ToString("s")
        }).ToList();

        // Salva no banco de dados
        var (inseridos, falhas) = _repo.InserirLote(reservas);

        // Tratamento de conflitos e mensagens de erro
        if (datas.Count == 1 && falhas.Count == 1)
        {
            MessageBox.Show("Este turno acabou de ser reservado. A tela será atualizada.",
                "Turno ocupado", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        else if (falhas.Count > 0)
        {
            var lista = string.Join(", ", falhas.Select(f =>
                DateTime.ParseExact(f, "yyyy-MM-dd", null).ToString("dd/MM")));

            MessageBox.Show(
                $"{inseridos} reserva(s) gravada(s).\n\nTurnos já ocupados: {lista}",
                "Reservas com conflito", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        Carregar();
    }

    private void BtnSair_Click(object sender, RoutedEventArgs e) => Close();
}
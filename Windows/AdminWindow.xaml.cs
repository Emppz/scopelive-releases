using System;
using System.Linq;
using System.Windows;
using KickMulti.Data;
using KickMulti.Models;

namespace KickMulti.Windows
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            SlotCombo.SelectedIndex = 0;

            CarregarProgramacoes();
        }

        private void BtnUsuarios_Click(
            object sender,
            RoutedEventArgs e)
        {
            var tela =
                new UserManagementWindow();

            tela.ShowDialog();
        }

        private void CarregarProgramacoes()
        {
            try
            {
                using var db = new AppDbContext();

                var lista =
                    db.Schedules.ToList();

                lista = lista
                    .OrderBy(x => x.ScheduleDate)
                    .ThenBy(x => x.StartTime)
                    .ToList();

                ScheduleGrid.ItemsSource =
                    lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "ERRO COMPLETO");
            }
        }

        private void Salvar_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                int slotId =
                    SlotCombo.SelectedIndex + 1;

                string url =
                    UrlBox.Text.Trim();

                string backupUrl =
                    BackupUrl.Text.Trim();

                if (string.IsNullOrWhiteSpace(url))
                {
                    MessageBox.Show(
                        "Informe uma URL da Kick.");
                    return;
                }

                if (ScheduleDate.SelectedDate == null)
                {
                    MessageBox.Show(
                        "Selecione uma data.");
                    return;
                }

                if (!TimeSpan.TryParse(
                    StartHour.Text,
                    out TimeSpan startTime))
                {
                    MessageBox.Show(
                        "Hora inicial inválida.");
                    return;
                }

                if (!TimeSpan.TryParse(
                    EndHour.Text,
                    out TimeSpan endTime))
                {
                    MessageBox.Show(
                        "Hora final inválida.");
                    return;
                }

                using var db =
                    new AppDbContext();

                var item =
                    new ScheduleEntry
                    {
                        SlotId = slotId,
                        ChannelUrl = url,
                        BackupChannelUrl = backupUrl,
                        ScheduleDate = DateTime.SpecifyKind(
                            ScheduleDate.SelectedDate.Value,
                            DateTimeKind.Utc),
                        StartTime = startTime,
                        EndTime = endTime
                    };

                db.Schedules.Add(item);

                db.SaveChanges();

                MessageBox.Show(
                    "Programação salva com sucesso.");

                UrlBox.Clear();
                BackupUrl.Clear();

                CarregarProgramacoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "ERRO COMPLETO");
            }
        }

        private void Excluir_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                if (ScheduleGrid.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Selecione uma programação.");
                    return;
                }

                var item =
                    (ScheduleEntry)ScheduleGrid.SelectedItem;

                using var db =
                    new AppDbContext();

                var registro =
                    db.Schedules.Find(item.Id);

                if (registro != null)
                {
                    db.Schedules.Remove(registro);

                    db.SaveChanges();
                }

                CarregarProgramacoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "ERRO COMPLETO");
            }
        }
    }
}
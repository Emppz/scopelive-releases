using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using KickMulti.Data;
using KickMulti.Services;
using KickMulti.Windows;

namespace KickMulti
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private int _minutosAssistidos = 0;
        private bool _mutado = false;

        private readonly Dictionary<int, string> _urlAtual =
            new()
            {
                { 1, "" },
                { 2, "" },
                { 3, "" },
                { 4, "" }
            };

        public MainWindow()
        {
            InitializeComponent();

            BtnAdmin.Visibility = Visibility.Collapsed;

            MostrarLogin();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMinutes(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void MostrarLogin()
        {
            var login = new LoginWindow();
            login.ShowDialog();

            if (!login.LoginSucesso)
            {
                Application.Current.Shutdown();
                return;
            }

            AtualizarCabecalho();

            if (SessionService.CurrentUser != null)
            {
                var user = SessionService.CurrentUser;

                if (user.Role == "Admin" ||
                    user.Role == "Moderador")
                {
                    BtnAdmin.Visibility = Visibility.Visible;
                }
            }

            VerificarProgramacoes();
        }

        private void AtualizarCabecalho()
        {
            if (SessionService.CurrentUser == null)
                return;

            var user = SessionService.CurrentUser;

            TxtUsuario.Text = $"👤 {user.Username}";

            if (user.Role == "Admin" ||
                user.Role == "Moderador")
            {
                TxtInfo.Text =
                    $"⭐ {user.Points} pontos | " +
                    $"⏱ {user.WatchHours} horas | " +
                    $"🛡 {user.Role}";
            }
            else
            {
                TxtInfo.Text =
                    $"⭐ {user.Points} pontos";
            }
        }

        private void BtnAdmin_Click(
            object sender,
            RoutedEventArgs e)
        {
            var admin = new AdminWindow();
            admin.ShowDialog();

            VerificarProgramacoes();
        }

        private async void BtnMute_Click(
            object sender,
            RoutedEventArgs e)
        {
            _mutado = !_mutado;

            string js = _mutado
                ? "document.querySelectorAll('video, audio').forEach(v => { v.volume = 0; });"
                : "document.querySelectorAll('video, audio').forEach(v => { v.volume = 1; });";

            if (Browser1.CoreWebView2 != null)
                try { await Browser1.CoreWebView2.ExecuteScriptAsync(js); } catch { }

            if (Browser2.CoreWebView2 != null)
                try { await Browser2.CoreWebView2.ExecuteScriptAsync(js); } catch { }

            if (Browser3.CoreWebView2 != null)
                try { await Browser3.CoreWebView2.ExecuteScriptAsync(js); } catch { }

            if (Browser4.CoreWebView2 != null)
                try { await Browser4.CoreWebView2.ExecuteScriptAsync(js); } catch { }

            BtnMute.Content = _mutado
                ? "🔊 Desmutar App"
                : "🔇 Mutar App";
        }

        private void Timer_Tick(
            object? sender,
            EventArgs e)
        {
            VerificarProgramacoes();

            if (SessionService.CurrentUser == null)
                return;

            _minutosAssistidos++;

            if (_minutosAssistidos < 60)
                return;

            _minutosAssistidos = 0;

            using var db = new AppDbContext();

            var user = db.Users.FirstOrDefault(
                x => x.Id == SessionService.CurrentUser.Id);

            if (user == null)
                return;

            user.WatchHours += 1;
            user.Points += 10;

            db.SaveChanges();

            SessionService.CurrentUser = user;

            AtualizarCabecalho();
        }

        private void VerificarProgramacoes()
        {
            var agora = DateTime.UtcNow;
            var hojeData = agora.Date;
            var hojeHora = agora.TimeOfDay;

            using var db = new AppDbContext();

            var programacoesAtivas = db.Schedules
                .AsEnumerable()
                .Where(s =>
                    s.ScheduleDate.Date == hojeData &&
                    s.StartTime <= hojeHora &&
                    s.EndTime >= hojeHora)
                .ToList();

            for (int slot = 1; slot <= 4; slot++)
            {
                var entrada = programacoesAtivas
                    .FirstOrDefault(s => s.SlotId == slot);

                if (entrada == null)
                {
                    if (_urlAtual[slot] != "")
                    {
                        CarregarSlot(slot, "");
                        _urlAtual[slot] = "";
                    }
                    continue;
                }

                var urlDesejada =
                    !string.IsNullOrWhiteSpace(entrada.ChannelUrl)
                        ? entrada.ChannelUrl
                        : entrada.BackupChannelUrl;

                if (urlDesejada == _urlAtual[slot])
                    continue;

                CarregarSlot(slot, urlDesejada);
                _urlAtual[slot] = urlDesejada;
            }
        }

        private async void CarregarSlot(int slot, string url)
        {
            var destino = string.IsNullOrWhiteSpace(url)
                ? "about:blank"
                : url;

            switch (slot)
            {
                case 1:
                    Browser1.Source = new Uri(destino);
                    if (destino != "about:blank")
                    {
                        Browser1.NavigationCompleted += async (s, e) =>
                        {
                            await System.Threading.Tasks.Task.Delay(3000);
                            try
                            {
                                await Browser1.CoreWebView2.ExecuteScriptAsync(
                                "document.querySelectorAll('video, audio').forEach(v => { v.volume = 1; v.muted = false; });");
                            }
                            catch { }
                        };
                    }
                    break;
                case 2:
                    Browser2.Source = new Uri(destino);
                    if (destino != "about:blank")
                    {
                        Browser2.NavigationCompleted += async (s, e) =>
                        {
                            await System.Threading.Tasks.Task.Delay(3000);
                            try
                            {
                                await Browser2.CoreWebView2.ExecuteScriptAsync(
                                "document.querySelectorAll('video, audio').forEach(v => { v.volume = 1; v.muted = false; });");
                            }
                            catch { }
                        };
                    }
                    break;
                case 3:
                    Browser3.Source = new Uri(destino);
                    if (destino != "about:blank")
                    {
                        Browser3.NavigationCompleted += async (s, e) =>
                        {
                            await System.Threading.Tasks.Task.Delay(3000);
                            try
                            {
                                await Browser3.CoreWebView2.ExecuteScriptAsync(
                                "document.querySelectorAll('video, audio').forEach(v => { v.volume = 1; v.muted = false; });");
                            }
                            catch { }
                        };
                    }
                    break;
                case 4:
                    Browser4.Source = new Uri(destino);
                    if (destino != "about:blank")
                    {
                        Browser4.NavigationCompleted += async (s, e) =>
                        {
                            await System.Threading.Tasks.Task.Delay(3000);
                            try
                            {
                                await Browser4.CoreWebView2.ExecuteScriptAsync(
                                "document.querySelectorAll('video, audio').forEach(v => { v.volume = 1; v.muted = false; });");
                            }
                            catch { }
                        };
                    }
                    break;
            }
        }
    }
}
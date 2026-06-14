using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using KickMulti.Data;
using KickMulti.Services;

namespace KickMulti.Windows
{
    public partial class LoginWindow : Window
    {
        public bool LoginSucesso { get; private set; }

        private static readonly string _credFile =
            Path.Combine(
                System.Environment.GetFolderPath(
                    System.Environment.SpecialFolder.ApplicationData),
                "KickMulti",
                "creds.json");

        public LoginWindow()
        {
            InitializeComponent();
            CarregarCredenciais();
        }

        private void CarregarCredenciais()
        {
            try
            {
                if (!File.Exists(_credFile))
                    return;

                var json = File.ReadAllText(_credFile);
                var creds = JsonSerializer.Deserialize<Credenciais>(json);

                if (creds == null) return;

                TxtUsuario.Text = creds.Usuario;
                TxtSenha.Password = creds.Senha;
            }
            catch { }
        }

        private void SalvarCredenciais(string usuario, string senha)
        {
            try
            {
                var dir = Path.GetDirectoryName(_credFile)!;
                Directory.CreateDirectory(dir);

                var creds = new Credenciais
                {
                    Usuario = usuario,
                    Senha = senha
                };

                File.WriteAllText(
                    _credFile,
                    JsonSerializer.Serialize(creds));
            }
            catch { }
        }

        private void TentarLogin()
        {
            string usuario = TxtUsuario.Text.Trim();
            string senha = TxtSenha.Password;

            using var db = new AppDbContext();

            var user = db.Users.FirstOrDefault(
                x => x.Username == usuario &&
                     x.PasswordHash == senha);

            if (user == null)
            {
                MessageBox.Show(
                    "Usuário ou senha inválidos.");
                return;
            }

            SalvarCredenciais(usuario, senha);

            SessionService.CurrentUser = user;
            LoginSucesso = true;
            Close();
        }

        private void Entrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            TentarLogin();
        }

        private void Campo_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                TentarLogin();
        }

        private void CriarConta_Click(
            object sender,
            RoutedEventArgs e)
        {
            var register = new RegisterWindow();
            register.ShowDialog();
        }
    }

    public class Credenciais
    {
        public string Usuario { get; set; } = "";
        public string Senha { get; set; } = "";
    }
}
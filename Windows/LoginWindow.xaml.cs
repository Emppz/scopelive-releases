using System.Linq;
using System.Windows;
using KickMulti.Data;
using KickMulti.Services;

namespace KickMulti.Windows
{
    public partial class LoginWindow : Window
    {
        public bool LoginSucesso { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Entrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            string usuario =
                TxtUsuario.Text.Trim();

            string senha =
                TxtSenha.Password;

            using var db =
                new AppDbContext();

            var user =
                db.Users.FirstOrDefault(
                    x => x.Username == usuario &&
                         x.PasswordHash == senha);

            if (user == null)
            {
                MessageBox.Show(
                    "Usuário ou senha inválidos.");

                return;
            }

            SessionService.CurrentUser =
                user;

            LoginSucesso = true;

            Close();
        }

        private void CriarConta_Click(
            object sender,
            RoutedEventArgs e)
        {
            var register =
                new RegisterWindow();

            register.ShowDialog();
        }
    }
}
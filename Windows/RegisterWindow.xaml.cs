using System.Linq;
using System.Windows;
using KickMulti.Data;
using KickMulti.Models;

namespace KickMulti.Windows
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void CriarConta_Click(
            object sender,
            RoutedEventArgs e)
        {
            string usuario = TxtUsuario.Text.Trim();

            string email = TxtEmail.Text.Trim();

            string senha = TxtSenha.Password;

            string confirmar = TxtConfirmar.Password;

            if (senha != confirmar)
            {
                MessageBox.Show(
                    "As senhas não coincidem.");

                return;
            }

            using var db = new AppDbContext();

            bool existe = db.Users.Any(
                x => x.Username == usuario);

            if (existe)
            {
                MessageBox.Show(
                    "Usuário já existe.");

                return;
            }

            var user = new User
            {
                Username = usuario,
                Email = email,
                PasswordHash = senha,
                Role = "Viewer",
                Points = 0,
                WatchHours = 0
            };

            db.Users.Add(user);

            db.SaveChanges();

            MessageBox.Show(
                "Conta criada com sucesso.");

            Close();
        }
    }
}
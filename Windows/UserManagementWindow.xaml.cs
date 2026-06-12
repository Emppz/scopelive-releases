using System.Linq;
using System.Windows;
using KickMulti.Data;
using KickMulti.Models;

namespace KickMulti.Windows
{
    public partial class UserManagementWindow : Window
    {
        public UserManagementWindow()
        {
            InitializeComponent();

            CarregarUsuarios();
        }

        private void CarregarUsuarios()
        {
            using var db = new AppDbContext();

            UsersGrid.ItemsSource =
                db.Users.ToList();
        }

        private User? UsuarioSelecionado()
        {
            return UsersGrid.SelectedItem as User;
        }

        private void AlterarCargo(string cargo)
        {
            var user = UsuarioSelecionado();

            if (user == null)
            {
                MessageBox.Show(
                    "Selecione um usuário.");

                return;
            }

            using var db = new AppDbContext();

            var dbUser =
                db.Users.FirstOrDefault(
                    x => x.Id == user.Id);

            if (dbUser == null)
                return;

            dbUser.Role = cargo;

            db.SaveChanges();

            CarregarUsuarios();
        }

        private void BtnViewer_Click(
            object sender,
            RoutedEventArgs e)
        {
            AlterarCargo("Viewer");
        }

        private void BtnModerador_Click(
            object sender,
            RoutedEventArgs e)
        {
            AlterarCargo("Moderador");
        }

        private void BtnAdmin_Click(
            object sender,
            RoutedEventArgs e)
        {
            AlterarCargo("Admin");
        }

        private void BtnAddPoints_Click(
            object sender,
            RoutedEventArgs e)
        {
            var user = UsuarioSelecionado();

            if (user == null)
            {
                MessageBox.Show(
                    "Selecione um usuário.");

                return;
            }

            using var db = new AppDbContext();

            var dbUser =
                db.Users.FirstOrDefault(
                    x => x.Id == user.Id);

            if (dbUser == null)
                return;

            dbUser.Points += 100;

            db.SaveChanges();

            CarregarUsuarios();
        }

        private void BtnRemovePoints_Click(
            object sender,
            RoutedEventArgs e)
        {
            var user = UsuarioSelecionado();

            if (user == null)
            {
                MessageBox.Show(
                    "Selecione um usuário.");

                return;
            }

            using var db = new AppDbContext();

            var dbUser =
                db.Users.FirstOrDefault(
                    x => x.Id == user.Id);

            if (dbUser == null)
                return;

            dbUser.Points -= 100;

            if (dbUser.Points < 0)
                dbUser.Points = 0;

            db.SaveChanges();

            CarregarUsuarios();
        }

        private void BtnDeleteUser_Click(
            object sender,
            RoutedEventArgs e)
        {
            var user = UsuarioSelecionado();

            if (user == null)
            {
                MessageBox.Show(
                    "Selecione um usuário.");

                return;
            }

            var result =
                MessageBox.Show(
                    $"Excluir usuário {user.Username} ?",
                    "Confirmar",
                    MessageBoxButton.YesNo);

            if (result != MessageBoxResult.Yes)
                return;

            using var db = new AppDbContext();

            var dbUser =
                db.Users.FirstOrDefault(
                    x => x.Id == user.Id);

            if (dbUser == null)
                return;

            db.Users.Remove(dbUser);

            db.SaveChanges();

            CarregarUsuarios();
        }
    }
}
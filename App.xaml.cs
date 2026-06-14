using System.Windows;
using Velopack;
using Velopack.Sources;

namespace KickMulti
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            VelopackApp.Build().Run();

            base.OnStartup(e);

            try
            {
                var source = new GithubSource(
                    "https://github.com/Emppz/kickmulti-releases",
                    null,
                    false);

                var manager = new UpdateManager(source);

                var update = await manager.CheckForUpdatesAsync();

                if (update != null)
                {
                    await manager.DownloadUpdatesAsync(update);
                    manager.ApplyUpdatesAndRestart(update);
                    return;
                }
            }
            catch
            {
                // Se não tiver internet, abre normalmente
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
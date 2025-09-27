using System.Windows;

namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Configuración global de la aplicación si es necesario
            this.ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
    }
}
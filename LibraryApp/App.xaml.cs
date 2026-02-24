using System.Windows;

namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных при запуске
            using (var context = new Data.LibraryContext())
            {
                context.Database.EnsureCreated();
                DbInitializer.Initialize(context);
            }
        }
    }
}
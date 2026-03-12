using Microsoft.Extensions.DependencyInjection;
using AviaUchet.Services;

namespace AviaUchet
{
    public partial class App : Application
    {
        public static DataBaseService Database { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "passengers.db3");
            Database = new DataBaseService(dbPath);

            MainPage = new AppShell();
        }
    }
}
using System.Configuration;
using System.Data;
using System.Windows;
using Vending_Machine.Source.Managers;
using Vending_Machine.Source.Service;

namespace Vending_Machine
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Manager 생성
            var cashVault = new CashVaultManager();
            var drinkInventory = new DrinkManager();
            var LoginManager = new LoginManager();
            // Service에 주입
            var vendingService = new VendingService(cashVault, drinkInventory, LoginManager);


            // View 실행
            new MainWindow(vendingService).Show();

        }
    }
}

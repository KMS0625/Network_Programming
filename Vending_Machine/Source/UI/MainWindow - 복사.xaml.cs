//using System.Diagnostics;
//using System.Windows;
//using System.Windows.Controls;
//using System.Xml.Linq;
//using Vending_Machine.Source.Managers;
//using Vending_Machine.Source.Models;
//using Vending_Machine.Source.Service;

//StartupUri="MainWindow.xaml"

//namespace Vending_Machine
//{
//    /// <summary>
//    /// Interaction logic for MainWindow.xaml
//    /// </summary>
//    public partial class MainWindow : Window
//    {
//        int gap = 20;

//        private CoinManager coinManager;
//        private InventoryManager inventoryManager;
//        private UserService userService;

//        Button [] DrinkBtn;
//        Button [] MoneyBtn;

//        public MainWindow()
//        {
//            InitializeComponent();

//            coinManager = new CoinManager();
//            inventoryManager = new InventoryManager();
//            userService = new UserService(coinManager, inventoryManager);

//            init_button();

//            BindDrinks();
//            BindMoneyButtons();

//            RefreshDrinks();
//            RefreshReturnMoney();

//            Debug.WriteLine("프로그램 시작");
//        }

//        private void init_button()
//        {
//            DrinkBtn = new Button[]
//            {
//                btnDrink1, btnDrink2, btnDrink3, btnDrink4,
//                btnDrink5, btnDrink6, btnDrink7, btnDrink8
//            };

//            MoneyBtn = new Button[]
//            {
//                btn10, btn50, btn100, btn500, btn1000
//            };

//            btnReturn.Tag = 19;

//            for (int i = 0; i < DrinkBtn.Length; i++)
//            {
//                DrinkBtn[i].Tag = i;
//            }

//            for (int i =  0; i < MoneyBtn.Length; i++)
//            {
//                MoneyBtn[i].Tag = (i+gap);
//            }
//        }

//        // set()
//        private void setDrinkButton(Button button, int drinkID)
//        {
//            string name = userService.GetDrinkName(drinkID);
//            int price = userService.GetDrinkPrice(drinkID);
//            int stock = userService.GetDrinkStock(drinkID);

//            button.Content = $"{name}\n{price}원\n재고:{stock}";
//        }

//        private void setMoneyButton(Button button, int MoneyID)
//        {
//            int unit = GetUnit(MoneyID);
//            string text = unit + "원";
//            button.Content = text;
//        }

//        private int GetUnit(int MoneyId)
//        {
//            int[] copy = userService.getCoinUnit().ToArray();
//            Array.Sort(copy);
//            int unit = copy[MoneyId - gap];

//            return unit;
//        }

//        // bind()
//        private void BindDrinks()
//        {
//            var drinks = userService.GetAllDrink();

//            for (int i = 0; i < DrinkBtn.Length; i++)
//            {
//                if (i < drinks.Count)
//                {
//                    DrinkBtn[i].Click += OnDrinkButtonClick;
//                    setDrinkButton(DrinkBtn[i], (i + 1));
//                }
//                else
//                {
//                    DrinkBtn[i].Content = "빈칸";
//                }

//                DrinkBtn[i].IsEnabled = true; // UI 상태는 Refresh에서 처리
//            }
//        }

//        private void BindMoneyButtons()
//        {
//            for (int i = 0; i < MoneyBtn.Length; i++)
//            {
//                MoneyBtn[i].Click += MoneyButton_Click;
//                setMoneyButton(MoneyBtn[i], (int)MoneyBtn[i].Tag);
//            }
//        }

//        // Event()
//        private void OnDrinkButtonClick(object sender, RoutedEventArgs e)
//        {
//            Button button = (Button)sender;

//            if (button.Content.Equals("빈칸"))
//            {
//                Debug.WriteLine("OnDrinkButtonClick : 음료가 없음");
//                return;
//            }

//            int tagId = (int)button.Tag;
//            userService.Purchase(tagId);

//            RefreshDrinks();
//            RefreshReturnMoney();
//        }

//        private void ReturnButton_Click(object sender, RoutedEventArgs e)
//        {
//            coinManager.ReturnBalance();

//            RefreshDrinks();
//            RefreshReturnMoney();
//        }


//        // Update()
//        private void RefreshReturnMoney()
//        {
//            txtMoney.Text = $"현재 금액 : {coinManager.CurrentBalance}원";
//        }

//        private void UpdateDrinkButton(Button button, int drinkId)
//        {
//            setDrinkButton(button, drinkId);
//            button.Tag = drinkId;
//            button.IsEnabled = userService.GetDrinkStock(drinkId) > 0 && userService.CanPurchase(drinkId);
//        }

//        private void RefreshDrinks()
//        {
//            string name;
//            int id;

//            for (int i = 0; i < DrinkBtn.Length; i++)
//            {
//                id = (i + 1);
//                name = userService.GetDrinkName(i+1);
//                if (name != null)
//                {
//                    UpdateDrinkButton(DrinkBtn[i], id);
//                }
//                else
//                {
//                    DrinkBtn[i].Content = "음료 없음";
//                    DrinkBtn[i].IsEnabled = false;
//                    DrinkBtn[i].Tag = null;
//                }
//            }
//        }
//        private void MoneyButton_Click(object sender, RoutedEventArgs e)
//        {
//            Button button = (Button)sender;

//            int tagId = (int)button.Tag;
//            int unit = GetUnit(tagId);
//            Debug.WriteLine(unit);
//            userService.InsertCoin(unit);

//            RefreshDrinks();
//            RefreshReturnMoney();
//        }

//        private void ShowChangeMessage(Dictionary<int, int> changeResult)
//        {
//            if (changeResult == null || changeResult.Count == 0)
//            {
//                MessageBox.Show("거스름돈이 없습니다.");
//                return;
//            }

//            string message = "거스름돈이 지급되었습니다:\n\n";

//            foreach (var coin in changeResult)
//            {
//                message += $"{coin.Key}원 x {coin.Value}개\n";
//            }

//            MessageBox.Show(message, "거스름돈", MessageBoxButton.OK, MessageBoxImage.Information);
//        }
//    }
//}
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using Vending_Machine.Source.Managers;
using Vending_Machine.Source.Models;
using Vending_Machine.Source.Service;

namespace Vending_Machine
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private VendingService _service;

        private Button [] _buyButtons;
        private Button [] _insertCashButtons;

        private Button _returnButton;

        public MainWindow(VendingService service)
        {
            _service = service;

            InitializeComponent();
            InitButtons();
        }

        private void InitButtons()
        {
            _buyButtons = new Button[]
            {
                btnDrink1, btnDrink2, btnDrink3, btnDrink4,
                btnDrink5, btnDrink6, btnDrink7, btnDrink8
            };

            _insertCashButtons = new Button[]
            {
                btn10, btn50, btn100, btn500, btn1000
            };

            _returnButton = btnReturn;

            BindInsertCashButton();
            BindBuyButton();
            BindReturnButton();

            UpdateInsertedMoneyText();
            UpdateALLInsertContent();
            UpdateALLBuyButton();

        }

        private void UpdateALLBuyButton()
        {
            for (int i = 0; i < _service.ItemSlotCount; i++)
            {
                UpdateBuyButton(_buyButtons[i]);
            }
        }

        private void UpdateALLInsertContent()
        {
            int length = Enum.GetNames<Denomination>().Length;
            for (int i = 0; i < length; i++)
                UpdateInsertCashButton(_insertCashButtons[i]);
        }

        private void BindBuyButton()
        {
            var count = _service.ItemSlotCount;

            for (int i = 0; i < count; i++)
            {
                _buyButtons[i].Tag = i;
                _buyButtons[i].Click += OnDrinkButtonClick;
            }
        }

        private void BindInsertCashButton()
        {
            int index = 0;
            foreach (Denomination denom in Enum.GetValues<Denomination>())
            {
                _insertCashButtons[index].Tag = denom;
                _insertCashButtons[index].Click += OnCashButtonClick;

                index++;
            }
        }
        private void BindReturnButton()
        {
            _returnButton.Click += OnReturnButtonClick;
        }
        private void UpdateBuyButtonContent(Button button, int flag, int remaining = 0)
        {
            int id = (int)button.Tag;

            if (flag == 1)
            {
                button.Content = $"준비 중...";
                return;
            }

            string name = _service.GetDrinkName(id);
            if (flag == 2)
            {
                button.Content = $"{name}가\n 매진 되었습니다...";
                return;
            }

            int price = _service.GetDrinkPrice(id);
            int stock = _service.GetDrinkStock(id);
            string text = $"{name}\n{price}원\n재고:{stock}";

            if (flag == 3)
            {
                text += $"\n{remaining}을 거스를 수 없음";
            }


            button.Content = text;
        }

        private void UpdateBuyButton(Button button)
        {
            int i = (int)button.Tag;

            int remaining = 0;
            int flag = 0;

            if (_service.CanPurchase(i, out flag, out remaining))
                _buyButtons[i].IsEnabled = true;
            else
                _buyButtons[i].IsEnabled = false; 

            UpdateBuyButtonContent(button, flag, remaining);
        }
        private void UpdateInsertCashButton(Button button)
        {
            int unit = (int)button.Tag;
            button.Content = $"{unit} 원";
        }

        private void UpdateInsertedMoneyText()
        {
            if (!_service.IsUsing)
                txtMoney.Text = "금액 입력 바람";
            else
                txtMoney.Text = $"현재 금액 : {_service.Balance}원";
        }

        private void OnDrinkButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            int id = (int)button.Tag;

            _service.Purchase(id);
            UpdateALLBuyButton();
            UpdateInsertedMoneyText();
        }
        

        private void OnCashButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Debug.WriteLine("Money 버튼 클릭");
            _service.InsertCash((Denomination)button.Tag);
            UpdateInsertedMoneyText();
            UpdateALLBuyButton();
        }

        private void OnReturnButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            _service.ReturnChange();
            UpdateInsertedMoneyText();
            UpdateALLBuyButton();
        }

        

        //private void UpdateDrinkButtonsContent()
        //{
        //    if 
        //}

        // Event()
        //private void OnDrinkButtonClick(object sender, RoutedEventArgs e)
        //{
        //    Button button = (Button)sender;

        //    if (button.Content.Equals("빈칸"))
        //    {
        //        Debug.WriteLine("OnDrinkButtonClick : 음료가 없음");
        //        return;
        //    }

        //    int tagId = (int)button.Tag;
        //    userService.Purchase(tagId);

        //    RefreshDrinks();
        //    RefreshReturnMoney();
        //}

        //private void ReturnButton_Click(object sender, RoutedEventArgs e)
        //{
        //    coinManager.ReturnBalance();

        //    RefreshDrinks();
        //    RefreshReturnMoney();
        //}


        // Update()
        //private void RefreshReturnMoney()
        //{
        //    txtMoney.Text = $"현재 금액 : {coinManager.CurrentBalance}원";
        //}

        //private void UpdateDrinkButton(Button button, int drinkId)
        //{
        //    setDrinkButton(button, drinkId);
        //    button.Tag = drinkId;
        //    button.IsEnabled = userService.GetDrinkStock(drinkId) > 0 && userService.CanPurchase(drinkId);
        //}

        //private void RefreshDrinks()
        //{
        //    string name;
        //    int id;

        //    for (int i = 0; i < DrinkBtn.Length; i++)
        //    {
        //        id = (i + 1);
        //        name = userService.GetDrinkName(i+1);
        //        if (name != null)
        //        {
        //            UpdateDrinkButton(DrinkBtn[i], id);
        //        }
        //        else
        //        {
        //            DrinkBtn[i].Content = "음료 없음";
        //            DrinkBtn[i].IsEnabled = false;
        //            DrinkBtn[i].Tag = null;
        //        }
        //    }
        //}

        //private void CashButton_Click(object sender, RoutedEventArgs e)
        //{
        //    Button button = (Button)sender;

        //    int tagId = (int)button.Tag;
        //    int unit = GetUnit(tagId);
        //    Debug.WriteLine(unit);
        //    userService.InsertCoin(unit);

        //    RefreshDrinks();
        //    RefreshReturnMoney();
        //}

        //private void ShowChangeMessage(Dictionary<int, int> changeResult)
        //{
        //    if (changeResult == null || changeResult.Count == 0)
        //    {
        //        MessageBox.Show("거스름돈이 없습니다.");
        //        return;
        //    }

        //    string message = "거스름돈이 지급되었습니다:\n\n";

        //    foreach (var coin in changeResult)
        //    {
        //        message += $"{coin.Key}원 x {coin.Value}개\n";
        //    }

        //    MessageBox.Show(message, "거스름돈", MessageBoxButton.OK, MessageBoxImage.Information);
        //}
    }
}
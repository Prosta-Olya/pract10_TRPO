using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Collections.ObjectModel;

namespace Pract7
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        private User DisplayUser = new User();
        private User CurrentUser = new User();
        private string folder = "Users";
        private User _user;
        public Page1()
        {
            _user = new User();
            InitializeComponent();
            panel2.DataContext = DisplayUser;
            RandomId();
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            DataContext = _user;
        }
        private void RandomId()
        {
            Random random = new Random();
            bool idExists;
            string id;
            do
            {
                id = random.Next(10000, 100000).ToString();
                string filePath = System.IO.Path.Combine(folder, $"D_{id}.json");
                idExists = File.Exists(filePath);
            } while (idExists);
            CurrentUser.Id = id;
        }
        private void Input(object sender, RoutedEventArgs e)
        {
            string id = TextBoxId.Text;
            string password = PasswordTextBox.Text;
            //if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
            //{
            //    MessageBox.Show("Заполните все поля для входа!");
            //    return;
            //}
            string filePath = System.IO.Path.Combine(folder, $"D_{id}.json");
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var user = JsonSerializer.Deserialize<User>(json);
                if (user.Password == password)
                {
                    MessageBox.Show("Вход выполнен успешно");
                    NavigationService.Navigate(new Page3(id));
                }
                else
                {
                    MessageBox.Show("Неверный пароль");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Пользователь не зарегистрирован");
                return;
            }
        }

        private void Registr(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page2());
        }
    }
}

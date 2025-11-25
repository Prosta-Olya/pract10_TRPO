using System;
using System.Collections.Generic;
using System.IO;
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

namespace Pract7
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        private User CurrentUser = new User();
        private string folder = "Users";
        public Page2()
        {
            InitializeComponent();
            panel1.DataContext = CurrentUser;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            RandomId();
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
        private void Registr(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.Password != TextBoxPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            //if (string.IsNullOrWhiteSpace(CurrentUser.Name) || string.IsNullOrWhiteSpace(CurrentUser.LastName) || string.IsNullOrWhiteSpace(CurrentUser.MiddleName) || string.IsNullOrWhiteSpace(CurrentUser.Specialisation) || string.IsNullOrWhiteSpace(CurrentUser.Password))
            //{
            //    MessageBox.Show("Заполните все поля для регистрации!");
            //    return;
            //}
            var user = new
            {
                Id = CurrentUser.Id,
                Name = CurrentUser.Name,
                LastName = CurrentUser.LastName,
                MiddleName = CurrentUser.MiddleName,
                Specialisation = CurrentUser.Specialisation,
                Password = CurrentUser.Password
            };
            string json = JsonSerializer.Serialize(user);
            string filePath = System.IO.Path.Combine(folder, $"D_{CurrentUser.Id}.json");
            MessageBox.Show("ID пользователя: " + CurrentUser.Id);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Вы зарегистрированы!");
            NavigationService.Navigate(new Page1());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

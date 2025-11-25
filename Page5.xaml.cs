using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Pract7
{
    /// <summary>
    /// Логика взаимодействия для Page5.xaml
    /// </summary>
    public partial class Page5 : Page
    {
        private Patient2 DisplayPatient;
        private string ID = string.Empty;
        private string folder = "Users";
        public Page5(string idPat, string name, string lastName, string middlename, string birthday, string phoneNumber, ObservableCollection<AppointmentStory> appointmentStories, string id)
        {
            DisplayPatient = new Patient2();
            DisplayPatient.Id = idPat;
            DisplayPatient.Name = name;
            DisplayPatient.LastName = lastName;
            DisplayPatient.MiddleName = middlename;
            DisplayPatient.Birthday = birthday;
            DisplayPatient.PhoneNumber = phoneNumber;
            DisplayPatient.AppointmentStories = appointmentStories;
            CalculateAge();
            CalculateLastAppointment();
            InitializeComponent();
            DataContext = DisplayPatient;
            panel5.DataContext = DisplayPatient;
            ID = id;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }
        private void CalculateAge()
        {
            string dateString = DisplayPatient.Birthday;
            if (DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
            {
                DateTime today = DateTime.Today;
                int age = today.Year - birthDate.Year;
                if (today.Month < birthDate.Month || (today.Month == birthDate.Month && today.Day < birthDate.Day))
                {
                    age--;
                }
                DisplayPatient.Age = age.ToString();
                if (age >= 18)
                {
                    DisplayPatient.Adult = "совершеннолетний";
                }
                else
                {
                    DisplayPatient.Adult = "несовершеннолетний";
                }
            }
        }
        private void CalculateLastAppointment()
        {
            var appointments = DisplayPatient.AppointmentStories;
            string format = "yyyy-MM-dd";
            var parsedDates = new List<DateTime>();

            foreach (var a in appointments)
            {
                if (DateTime.TryParseExact(a.Date, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    parsedDates.Add(date);
                }
            }

            if (parsedDates.Count > 0)
            {
                DateTime last = parsedDates.Max();
                int days = (DateTime.Today - last.Date).Days;
                DisplayPatient.LastAppointment = days.ToString();
            }
            else
            {
                DisplayPatient.LastAppointment = "Первый прием в клинике";
            }
        }

        private void Click(object sender, RoutedEventArgs e)
        {
            string filePath = System.IO.Path.Combine(folder, $"D_{ID}.json");
            if (!File.Exists(filePath)) return;

            var user = JsonSerializer.Deserialize<User>(File.ReadAllText(filePath));

            var page6 = new Page6(
                DisplayPatient.Id,
                DisplayPatient.Name,
                DisplayPatient.LastName,
                DisplayPatient.MiddleName,
                DisplayPatient.Birthday,
                DisplayPatient.PhoneNumber,
                DisplayPatient.AppointmentStories,
                user.Id
            );

            NavigationService.Navigate(page6);
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
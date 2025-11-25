using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для Page4.xaml
    /// </summary>
    public partial class Page4 : Page
    {
        private Patient2 CurrentPatient = new Patient2();
        private string folder2 = "Patients";
        ObservableCollection<Patient2> Patients;
        public Page4(ObservableCollection<Patient2> Patient)
        {
            InitializeComponent();
            panel6.DataContext = CurrentPatient;
            if (!Directory.Exists(folder2))
            {
                Directory.CreateDirectory(folder2);
            }
            Patients = Patient;
        }
        private void LoadPatients()
        {
            Patients.Clear();
            string[] jsonFiles = Directory.GetFiles(folder2, "P_*.json");
            foreach (string filePath2 in jsonFiles)
            {
                string json2 = File.ReadAllText(filePath2);
                var patient = JsonSerializer.Deserialize<Patient2>(json2);

                if (patient == null) continue;

                Patients.Add(patient);
            }
        }
        private string RandomId2()
        {
            Random random = new Random();
            bool idExists;
            string id;
            do
            {
                id = random.Next(1000000, 10000000).ToString();
                string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
                idExists = File.Exists(filePath);
            } while (idExists);
            return id;
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            string id = RandomId2();
            //if (string.IsNullOrWhiteSpace(CurrentPatient.Name) || string.IsNullOrWhiteSpace(CurrentPatient.LastName) || string.IsNullOrWhiteSpace(CurrentPatient.MiddleName))
            //{
            //    MessageBox.Show("Заполните все поля для добавления!");
            //    return;
            //}
            var patient = new
            {
                Id = id,
                Name = CurrentPatient.Name,
                LastName = CurrentPatient.LastName,
                MiddleName = CurrentPatient.MiddleName,
                Birthday = CurrentPatient.Birthday,
                PhoneNumber = CurrentPatient.PhoneNumber,
                AppointmentStories = CurrentPatient.AppointmentStories
            };
            string json = JsonSerializer.Serialize(patient);
            string filePath = System.IO.Path.Combine(folder2, $"P_{id}.json");
            MessageBox.Show("ID пациента: " + id);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Пациент добавлен!");
            LoadPatients();
            NavigationService.GoBack();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

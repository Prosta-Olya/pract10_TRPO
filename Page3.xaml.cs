using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
using System.Xml.Linq;

namespace Pract7
{
    /// <summary>
    /// Логика взаимодействия для Page3.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        public ObservableCollection<Patient2> Patients { get; set; } = new();

        private Patient2? _selectedPatient;
        public Patient2? SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                _selectedPatient = value;
                OnPropertyChanged();
            }
        }
        private SystemState State = new SystemState();
        public string CurrentDoctor => State.Current;
        private string folder = "Users";
        private string folder2 = "Patients";
        private string ID = string.Empty;
        public Page3(string id)
        {
            InitializeComponent();
            DataContext = this;
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            if (!Directory.Exists(folder2))
            {
                Directory.CreateDirectory(folder2);
            }

            string name = "";
            string lastName = "";
            string middleName = "";
            string specialisation = "";
            string filePath = System.IO.Path.Combine(folder, $"D_{id}.json");
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var user = JsonSerializer.Deserialize<User>(json);
                name = user.Name;
                lastName = user.LastName;
                middleName = user.MiddleName;
                specialisation = user.Specialisation;
            }
            State.Current = $"{lastName} {name} {middleName} {specialisation}";
            ID = id;
            LoadPatients();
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
        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page4(Patients));
        }

        private void Start(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Пациент не выбран");
                return;
            }
            else
            {
                string id = SelectedPatient.Id;
                string name = SelectedPatient.Name;
                string lastName = SelectedPatient.LastName;
                string middleName = SelectedPatient.MiddleName;
                string birthday = SelectedPatient.Birthday;
                string phoneNumber = SelectedPatient.PhoneNumber;
                ObservableCollection<AppointmentStory> appointmentStories = SelectedPatient.AppointmentStories;
                NavigationService.Navigate(new Page5(id, name, lastName, middleName, birthday, phoneNumber, appointmentStories,ID));
            }
        }

        private void Change(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }
            string id = SelectedPatient.Id;
            string name = SelectedPatient.Name;
            string lastName = SelectedPatient.LastName;
            string middleName = SelectedPatient.MiddleName;
            string birthday = SelectedPatient.Birthday;
            string phoneNumber = SelectedPatient.PhoneNumber;
            ObservableCollection<AppointmentStory> appointmentStories = SelectedPatient.AppointmentStories;
            NavigationService.Navigate(new Page6(id, name, lastName, middleName, birthday, phoneNumber, appointmentStories, ID));
        }

        private void Click(object sender, MouseButtonEventArgs e)
        {

        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

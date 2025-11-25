using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Логика взаимодействия для Page6.xaml
    /// </summary>
    public partial class Page6 : Page, INotifyPropertyChanged 
    {
        private User CurrentUser = new User();
        private Patient2 CurrentPatient;
        private string folder2 = "Patients";
        public Page6(string idPat, string name, string lastName, string middlename, string birthday, string phoneNumber, ObservableCollection<AppointmentStory> appointmentStories, string id)
        {
            CurrentPatient = new Patient2();
            CurrentPatient.Id = idPat;
            CurrentPatient.Name = name;
            CurrentPatient.LastName = lastName;
            CurrentPatient.MiddleName = middlename;
            CurrentPatient.Birthday = birthday;
            CurrentPatient.PhoneNumber = phoneNumber;
            CurrentPatient.AppointmentStories = appointmentStories;
            CurrentUser.Id = id;
            if (appointmentStories.Count > 0)
            {
                var last = appointmentStories[^1];
                Date = DateTime.TryParse(last.Date, out var dt) ? dt : (DateTime?)null;
                Diagnosis = last.Diagnosis;
                Recomendations = last.Recomendations;
            }
            InitializeComponent();
            DataContext = this;
            if (!Directory.Exists(folder2))
            {
                Directory.CreateDirectory(folder2);
            }

        }
        public DateTime? Date
        {
            get => _date;
            set
            {
                _date = value;
                OnPropertyChanged();
            }
        }
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                _diagnosis = value;
                OnPropertyChanged();
            }
        }
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                _recomendations = value;
                OnPropertyChanged();
            }
        }
        private DateTime? _date = null;
        private string _diagnosis = string.Empty;
        private string _recomendations = string.Empty;
        private void Save(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Diagnosis) || string.IsNullOrWhiteSpace(Recomendations))
            {
                MessageBox.Show("Заполните все поля для сохранения!");
                return;
            }

            var story = new AppointmentStory
            {
                Date = Date?.ToString("yyyy-MM-dd") ?? string.Empty,
                DoctorId = CurrentUser.Id,
                Diagnosis = Diagnosis,
                Recomendations = Recomendations
            };

            CurrentPatient.AppointmentStories.Add(story);
            string json = JsonSerializer.Serialize(CurrentPatient, new JsonSerializerOptions { WriteIndented = true });
            string filePath = System.IO.Path.Combine(folder2, $"P_{CurrentPatient.Id}.json");

            File.WriteAllText(filePath, json);
            MessageBox.Show("Изменения сохранены");
            NavigationService.GoBack();
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            Date = null;
            Diagnosis = string.Empty;
            Recomendations = string.Empty;
            MessageBox.Show("Данные сброшены");
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

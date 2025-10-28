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
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_praktika3.Classes;

namespace WPF_praktika3.Pages
{
    public partial class MainForm : Page
    {
        private Users CurrentUser { get; set; }
        public ObservableCollection<Pacient> Pacients{ get; set; } = new();
        public Pacient SelectedPacient { get; set; }

        public MainForm(Users users)
        {
            InitializeComponent();
            CurrentUser = users;

            DataContext = this;

            LoadPacients();
        }

        private void Main_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPacients();
        }

        private void LoadPacients()
        {
            string dir = "pacients";

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            Pacients.Clear();

            foreach (var file in Directory.GetFiles(dir, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var pacient = JsonSerializer.Deserialize<Pacient>(json);
                    if (pacient != null)
                        Pacients.Add(pacient);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке пациента из файла {file}: {ex.Message}");
                }
            }
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPacient());
            LoadPacients();
        }

        private void Button_Click_Reception(object sender, RoutedEventArgs e)
        {
            if (PacientListView.SelectedItem is Pacient selected)
            {
                SelectedPacient = selected;
                NavigationService.Navigate(new ReceptionPacient(CurrentUser,selected, Pacients));
            }
            else
            {
                MessageBox.Show("Выберите пациента из списка");
            }
        }

        private void Button_Click_Edit(object sender, RoutedEventArgs e)
        {
            if (PacientListView.SelectedItem is Pacient selected)
            {
                SelectedPacient = selected;
                NavigationService.Navigate(new EditAboutPacient(selected, Pacients));
            }
            else
            {
                MessageBox.Show("Выберите пациента из списка");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Numerics;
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
using WPF_praktika3.Classes;

namespace WPF_praktika3.Pages
{
    public partial class RegisterUser : Page
    {
        public RegisterUser()
        {
            InitializeComponent();
        }

        private string RandomGenerateKey()
        {
            Random random = new Random();
            string key;
            string userDirectory = "users";

            Directory.CreateDirectory(userDirectory);

            string projectDirectory = AppDomain.CurrentDomain.BaseDirectory;

            do
            {
                int number = random.Next(10000, 100000);
                key = $"D_{number}";
            }
            while (File.Exists(System.IO.Path.Combine(projectDirectory, key + ".json")));

            return key;
        }

        private void Button_Click_SignIn(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Button_Click_Register(object sender, RoutedEventArgs e)
        {
            var doctor = (Users)Resources["user"];
            string key = RandomGenerateKey();

            string filePath = $"users\\{key}.json";

            var strJson = JsonSerializer.Serialize(doctor);

            File.WriteAllText(filePath, strJson);

            MessageBox.Show($"Вы успешно зарегистрировались ваш идентификатор:{key}");
            NavigationService.GoBack();
        }
    }
}

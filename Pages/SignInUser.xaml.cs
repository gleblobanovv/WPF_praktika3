using System;
using System.Collections.Generic;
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
    public partial class SignInUser : Page
    {
        public SignInUser()
        {
            InitializeComponent();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var user = (Users)Resources["user"];

            string userId = txtId.Text;
            string userPassword = txtPassword.Text;
            string filePath = $"users\\{userId}.json";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Неверный ID или пароль");
                return;
            }

            string strFromFile = File.ReadAllText(filePath);
            var userFromFile = JsonSerializer.Deserialize<Users>(strFromFile);

            if (userPassword == userFromFile.Password)
            {

                NavigationService.Navigate(new MainForm(userFromFile));
            }
            else
            {
                MessageBox.Show("Не верный ID или пароль");
            }
        }

        private void Button_Click_Register(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterUser());
        }
    }
}

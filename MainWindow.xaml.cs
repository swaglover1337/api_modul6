using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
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

namespace api_modul6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string fullName = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetDataButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "http://localhost:4444/TransferSimulator/fullName";
                    string jsonAnswer = await client.GetStringAsync(url);

                    jsonAnswer = jsonAnswer.Replace("{", "");
                    jsonAnswer = jsonAnswer.Replace("}", "");
                    jsonAnswer = jsonAnswer.Replace("\"", "");
                    jsonAnswer = jsonAnswer.Replace("value :", "");

                    fullName = jsonAnswer.Trim();
                    FullNameText.Text = fullName;
                    ResultText.Text = "";
                }

            }
            catch (Exception ex)
            { 
                MessageBox.Show("Ошибка: " + ex.Message,
                    "Ошибка API",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(fullName))
            {
                ResultText.Text = "Получите данные";
                return;
            }

            string Forbidden = "0123456789!@#$%^&*():;_-+=[]{}<>?/|\\&";

            if (fullName.Intersect(Forbidden).Count() > 0)
            {
                ResultText.Text = "Запрещённые символы";
                return;
            }

            ResultText.Text = "ФИО корректно";

        }
    }
}

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MarkManagement.Models;

namespace MarkManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MarkManagementContext context = new MarkManagementContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        public UserAccount? Login(string email, string password)
        {
            return context.UserAccounts.FirstOrDefault(check => check.Email == email.Trim().ToLower() &&
            check.PasswordHash == password.ToLower());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string email = dbLogin.Text;
            string password = dbPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Notification",
                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            if (!(email.Contains("@student.edu")
               || email.Contains("@teacher.edu") || email.Contains("@example.com")))
            {
                MessageBox.Show("Email Invaild. Please enter again email", "Notification",
                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (password.Length <= 3)
            {
                MessageBox.Show("Length of password less than 3", "Notification",
                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            UserAccount? check = Login(email, password);
            if (check == null)
            {
                MessageBox.Show("Email or Password Invaild", "Notification",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //if (check.Role.Equals("Student"))
            //{
            //    StudentWindow student = new();
            //    this.Hide();
            //    student.Show();
            //    return;
            //}

            if (check.Role.Equals("Admin"))
            {
                AdminWindow admin = new();
                this.Hide();
                admin.Show();
                return;
            }

            TeacherWindow teacher = new();
            this.Hide();
            teacher.Show();
        }
    }
}
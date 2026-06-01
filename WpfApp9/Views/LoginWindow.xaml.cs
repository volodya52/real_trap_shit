using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp9.Models;

namespace WpfApp9.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public ShoesContext db = new ShoesContext();
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (GuestCB.IsChecked == true)
            {
                MessageBox.Show("Вы войдете как гость", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                TovarsWindow tw = new TovarsWindow(null);
                tw.Show();
                this.Close();
            }
            else
            {
                User user = db.Users.FirstOrDefault(u=>u.Login == LoginTB.Text);
                if (LoginTB.Text != user.Login)
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                }
                else if (PasswordPB.Password != user.Password)
                {
                    MessageBox.Show("Введен неверный пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Вход в аккаунт {user.Fio}", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    TovarsWindow tw = new TovarsWindow(user);
                    tw.Show();
                    this.Close();
                }
            }
        }
    }
}

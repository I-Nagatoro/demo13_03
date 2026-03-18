using Avalonia.Controls;
using demo13_03.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Linq;

namespace demo13_03
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new User();
        }

        ///<summary>
        /// Валидация входа, проверка корректности данных, по клику входа по паролю
        ///</summary>
        private void Enter_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var ExUser = DataContext as User;
            var context = new DbContext1();
            if (ExUser != null)
            {
                var dbuser = context.Users.Where(x => x.Login == ExUser.Login).FirstOrDefault();
                if (dbuser != null)
                {
                    if (dbuser.Password == ExUser.Password)
                    {
                        var win = new CatalogWindow(dbuser);
                        win.Show();
                        Close();
                    }
                    else
                    {
                        var msg = MessageBoxManager.GetMessageBoxStandard("Error", "Введите корректный пароль", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                        msg.ShowAsPopupAsync(this);
                    }
                }
                else
                {
                    var msg = MessageBoxManager.GetMessageBoxStandard("Error", "Введите корректный логин", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    msg.ShowAsPopupAsync(this);
                }
            }
        }
        ///<summary>
        /// Вход как гость
        ///</summary>
        private void Guest_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var win = new CatalogWindow();
            win.Show();
            Close();
        }
    }
}
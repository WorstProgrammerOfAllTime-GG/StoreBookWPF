using BookStore.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace BookStore
{
    /// <summary>
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        private readonly AuthService _authService;
        public Registration(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            string name = TextBoxName.Text;
            string secondname = TextBoxSecondName.Text;
            string patronymic = TextBoxPatronymic.Text;
            string datebirth = TextBoxDateBirth.Text;
            string email = TextBoxEmail.Text;
            string phone = TextBoxPhone.Text;
            string password = TextBoxPassword.Password;
            string passwordrepeat = TextBoxPasswordRepeat.Password;
            List<FeildErrors> errors = await _authService.RegistrationUser(name,secondname,patronymic,datebirth,email,phone,password,passwordrepeat);                    
            if (errors.Count>0)
            {             
                var allErrors = string.Join(Environment.NewLine, errors.Select(e=>e.ErrorMessage));
                MessageBox.Show(allErrors, "Ошибки при регистрации", MessageBoxButton.OK, MessageBoxImage.Warning);
                foreach (FeildErrors field in errors)
                {
                    switch (field.FeildName)
                    {
                        case "Name": TextBoxName.Clear(); break;
                        case "SecondName": TextBoxSecondName.Clear(); break;
                        case "Patronymic": TextBoxPatronymic.Clear(); break;
                        case "DateBirth": TextBoxDateBirth.SelectedDate = null; break;
                        case "Email": TextBoxEmail.Clear(); break;
                        case "PhoneNumber": TextBoxPhone.Clear(); break;
                        case "Password": TextBoxPassword.Clear(); break;
                        case "PasswordRepeat": TextBoxPassword.Clear(); TextBoxPasswordRepeat.Clear(); break;
                    }
                }
            }            
            
        }
    }
}

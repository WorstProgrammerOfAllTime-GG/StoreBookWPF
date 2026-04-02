using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace BookStore.Services
{
    public class AuthService
    {
        public event EventHandler SuccessfulReg;
        private readonly AgePolicy _agepolicy;
        private readonly StoreService _storeService;
        public AuthService(AgePolicy agePolicy, StoreService storeService)
        {
             _agepolicy = agePolicy;
             _storeService = storeService;
        }
        public async Task<List<FeildErrors>> RegistrationUser(string name, string secondName, string patronymic,
             string dateBirth, string email,string phoneNumber, string password, string passwordRepeat)
        {
            var errors = new List<FeildErrors>();

            void AddError(bool condition, string field, string message)
            {
                if (condition) errors.Add(new FeildErrors(field, message));
            }

            AddError(string.IsNullOrWhiteSpace(name), "Name", "Имя не может быть пустым!");
            AddError(string.IsNullOrWhiteSpace(secondName), "SecondName", "Фамилия не может быть пустой!");
            AddError(string.IsNullOrWhiteSpace(patronymic), "Patronymic", "Отчество не может быть пустым!");

            if (!DateOnly.TryParse(dateBirth, out var date))
            {
                errors.Add(new FeildErrors("DateBirth", "Неверный формат даты!"));
            }
            else
            {
                int age = _agepolicy.CalculateAge(date);
                AddError(age < 14, "DateBirth", "Возраст не проходит проверку!");
            }

            AddError(!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), "Email", "Неверный формат почты!");
            AddError(!Regex.IsMatch(phoneNumber, @"^\+?\d{10,15}$"), "PhoneNumber", "Неверный формат телефона!");
            AddError(password.Length < 8 || password.Length > 25, "Password", "Неверно введен пароль!");
            AddError(password != passwordRepeat, "PasswordRepeat", "Пароли не совпадают!");

            if (errors.Count == 0)
            {
                await _storeService.CreateUser(name, secondName, patronymic, date, email, phoneNumber, password);
                SuccessfulReg?.Invoke(this, EventArgs.Empty);
            }               
            return errors;                          
        }
    }
}

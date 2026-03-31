using BookStore.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Models
{
    public class User
    {
        public int  ID { get; init; }
        public string ? Name { get; set; }
        public string ? SecondName { get; set; }
        public string ? Patronymic { get; set; }
        DateOnly DateBirth { get; set; }
        public string ? Email { get; set; }
        public string? Phone { get; set; }
        public string ? Password { get; set; }
        public Role Role { get; set; }
        List<Role> roles {  get; set; } = new List<Role>();

        public User(int id,string name, string secondName, string patronymic, DateOnly dateBirth,
            string email, string phoneNumber, string password,Role role = Role.Reader)
        {
            ID = id; Name = name; SecondName = secondName; Patronymic = patronymic; 
            DateBirth = dateBirth; Email = email; Phone = phoneNumber; Password = password;
            roles.Add(role);
        }

    }
}

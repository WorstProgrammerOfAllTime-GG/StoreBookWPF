using BookStore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Services
{
    public class Store
    {
        private List<User> _users = new List<User>();
        public List <User> Users
        {
            get => _users;
            set => _users = value ?? new List<User>();
        }           
        public List<Book> Books { get; set; } = new List <Book> ();
        private const string userPath = "user.json";
        private readonly Storage _storage;
        public Store(Storage storage)
        {
            _storage = storage;     
        }

        public async Task AddAndSaveUsers(User user)
        {          
            Users.Add(user);
            await _storage.SaveAsync(Users,userPath);
        }

        public async Task LoadUsers()
        {
           Users = await _storage.LoadAsync<List<User>>(userPath);
        }
        public int CreateID()
        {
            int lastID;
            if (Users is null || Users.Count == 0)
                lastID = 0;
            else lastID = Users.Max(u => u.ID);         
            return ++lastID;
        }


    }
}

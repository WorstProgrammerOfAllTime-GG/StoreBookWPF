using BookStore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Services
{
    public class Store
    {
        private List <User> users = new List <User> ();
        private List<Book> books = new List <Book> ();
        private const string userPath = "user.json";
        private readonly Storage _storage;
        public Store(Storage storage)
        {
            _storage = storage;     
        }

        public async Task AddUser(User user)
        {          
            users.Add(user);
            await _storage.SaveAsync(users,userPath);
        }
        public int CreateID()
        {
            int lastID;
            if (users.Count == 0)
                lastID = 0;
            else lastID = users.Max(u => u.ID);         
            return ++lastID;
        }
    }
}

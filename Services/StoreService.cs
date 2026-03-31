using System;
using System.Collections.Generic;
using System.Text;
using BookStore.Models;

namespace BookStore.Services
{
    public class StoreService
    {
        private readonly Store _store;
        public StoreService(Store store)
        {
            _store = store;    
        }
        public async Task CreateUser(string name, string secondName, string patronymic, DateOnly dateBirth,
            string email, string phoneNumber, string password)
        {
            int id = _store.CreateID();
            await _store.AddUser(new User(id,name,secondName,patronymic,dateBirth,email,phoneNumber,password));            
        }      
    }
}

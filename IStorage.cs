using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore
{
    interface IStorage
    {
        public Task<T?> LoadAsync<T>(string path);
        public Task SaveAsync<T>(T data, string path);       
    }
}

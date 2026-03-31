using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace BookStore
{
    public class Storage : IStorage
    {
        public async Task<T?> LoadAsync<T>(string path)
        {
            if (!File.Exists(path))
            {
                return default;
            }
            using(FileStream fs = new FileStream(path,FileMode.Open))
            {
                if (fs.Length == 0)
                {
                    return default;
                }
               return await JsonSerializer.DeserializeAsync<T>(fs);
            }
        }

        public async Task SaveAsync<T>(T data, string path)
        {
            using (FileStream fs = new FileStream(path,FileMode.Create))
            {
                await JsonSerializer.SerializeAsync(fs, data);
            }
        }
    }
}

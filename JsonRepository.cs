using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_And_Project_tracker
{
    public class JsonRepository<T> : IRepository<T>
    {
        private string _filePath;
        private JsonSerializerOptions _options;

        public JsonRepository(string filePath)
        {
            _filePath = filePath;
            _options = new JsonSerializerOptions();
            _options.WriteIndented = true;
            _options.Converters.Add(new JsonStringEnumConverter());
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (JsonException)
            {
                return HandleBadFile();
            }
            catch (InvalidTaskException)
            {
                return HandleBadFile();
            }
        }

        public void Save(List<T> items)
        {
            string json = JsonSerializer.Serialize(items, _options);
            File.WriteAllText(_filePath, json);
        }

        private List<T> HandleBadFile()
        {
            string backupPath = _filePath + ".bak";
            File.Copy(_filePath, backupPath, true);
            Console.WriteLine("Warning: " + _filePath + " could not be read. A copy was saved as " + backupPath + ".");
            return new List<T>();
        }
    }
}
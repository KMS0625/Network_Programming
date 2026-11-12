using System.IO;
using System.Text.Json;

namespace Vending_Machine.Source.Managers
{
    public static class FileManager
    {
        public static T LoadJson<T>(string path) where T : new()
        {
            if (!File.Exists(path))
            {
                return new T();
            }

            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new T();
            }

            return JsonSerializer.Deserialize<T>(json) ?? new T();
        }

        public static void SaveJson<T>(string path, T data)
        {
            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(path, json);
        }
    }
}
using System;
using System.IO;

namespace VideoStreamingDownloader.Common.Utils
{
    internal class JsonFileManager<T> where T : class, new()
    {
        private readonly string _filePath;

        internal JsonFileManager(string filePath)
        {
            _filePath = filePath;
        }

        internal void Save(T data)
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = Json.Serialize(data, true);
            File.WriteAllText(_filePath, json);
        }

        internal T Load()
        {
            if (!File.Exists(_filePath))
            {
                Program.LoggerService.LogWarning($"No {typeof(T)} file found");
                return new T();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return Json.Deserialize<T>(json) ?? new T();
            }
            catch (Exception ex)
            {
                Program.LoggerService.LogError($"{typeof(T)} failed to load, using defaults", ex);
                return new T();
            }
        }
    }
}
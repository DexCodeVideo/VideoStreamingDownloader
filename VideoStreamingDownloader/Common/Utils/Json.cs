using System.Text.Json;

namespace VideoStreamingDownloader.Common.Utils
{
    internal static class Json
    {
        public static string Serialize<T>(T obj, bool writeIndented = false)
        {
            return JsonSerializer.Serialize(obj, new JsonSerializerOptions
            {
                WriteIndented = writeIndented
            });
        }

        public static T Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}

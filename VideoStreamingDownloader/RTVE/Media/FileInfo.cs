using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using VideoStreamingDownloader.RTVE.DTOs.Response;

namespace VideoStreamingDownloader.RTVE.Media
{
    internal class FileInfos : List<FileInfo>
    {
    }

    internal class FileInfo
    {
        [JsonInclude]
        public string Id { get; private set; }

        [JsonInclude]
        public string Title { get; private set; }

        [JsonInclude]
        public int Duration { get; private set; }

        [JsonIgnore]
        public string Description { get; private set; }

        [JsonConstructor]
        private FileInfo() { }

        internal FileInfo(string id, string title, int duration, string description)
        {
            Id = id;
            Title = title;
            Duration = duration;
            Description = description;
        }

        internal static FileInfo Create(MediaResponse mediaResponse)
        {
            var item = mediaResponse.Page.Items.FirstOrDefault();
            return new FileInfo(item.Id, item.LongTitle, item.Duration, CleanHtml(item.Description));
        }

        private static string CleanHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            string text = Regex.Replace(input, "<[^>]+>", " ");

            text = WebUtility.HtmlDecode(text);

            return Regex.Replace(text, @"\s+", " ").Trim();
        }
    }
}

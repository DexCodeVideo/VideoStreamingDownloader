using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using VideoStreamingDownloader.Common.Utils;


namespace VideoStreamingDownloader.Common.User
{
    internal class Settings
    {
        [JsonInclude]
        internal string TempPath { get; private set; } = "C:\\Temp";
        [JsonInclude]
        internal string DefaultDownloadPath { get; private set; } = GetDownloadPath();
        [JsonInclude]
        internal int SimultaneousDownloads { get; private set; } = 5;
        [JsonInclude]
        internal string Language { get; private set; } = "ca";
        [JsonInclude]
        internal bool AddTxtDescription { get; private set; } = false;

        static JsonFileManager<Settings> _jsonFileManager = new JsonFileManager<Settings>(Path.Combine(Program.UserDataDirectory, "Settings.json"));

        internal static Settings Get()
        {
            return _jsonFileManager.Load();
        }

        internal void Save(string tempPath, string defaultDownloadPath, int simultaneousDownloads, string language, bool addTxtDescription)
        {
            TempPath = tempPath;
            DefaultDownloadPath = defaultDownloadPath;
            SimultaneousDownloads = simultaneousDownloads;
            Language = language;
            AddTxtDescription = addTxtDescription;

            _jsonFileManager.Save(this);
        }

        private static string GetDownloadPath()
        {
            return SHGetKnownFolderPath(new Guid("374DE290-123F-4565-9164-39C4925E467B"), 0);
        }

        [DllImport("shell32", CharSet = CharSet.Unicode,
                    ExactSpelling = true, PreserveSig = false)]
        private static extern string SHGetKnownFolderPath(
            [MarshalAs(UnmanagedType.LPStruct)]
         Guid rfid, uint dwFlags, uint hToken = default);
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace VideoStreamingDownloader.Common.Downloads
{
    internal class Utils
    {
        private readonly static string _decryptFile = Path.Combine(Program.ResourcesDirectory, "mp4decrypt.exe");
        private readonly static string _ffmpegFile = Path.Combine(Program.ResourcesDirectory, "ffmpeg.exe");
        private readonly static string _l3KeyExtractFile = Path.Combine(Program.ResourcesDirectory, "l3-cli.exe");
        private readonly static string _CDMsFolder = Path.Combine(Program.ResourcesDirectory, "CDMs");

        internal static string GetTempFolder(string originId, string fileId)
        {
            return $"{VideoStreamingDownloader.Program.User.Settings.TempPath}\\VideoStreamingDownloader\\{originId}\\{fileId}";
        }

        internal static string CreateFilename(string destinationPath, string title)
        {
            string _title = string.IsNullOrEmpty(title) ? Guid.NewGuid().ToString() : title;
            return $"{destinationPath}\\{GetSafeFilename(_title)}.mp4";
        }

        private static string GetSafeFilename(string filename)
        {
            return string.Join("", filename.Split(Path.GetInvalidFileNameChars()));
        }

        internal static void CreateDirectory(string folder)
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
        }

        internal static async Task DecryptFile(string filepath, string decryptKey)
        {
            string tempFile = Path.GetDirectoryName(filepath) + $"\\{Guid.NewGuid()}.mp4";
            var command = $"--key {decryptKey} \"{filepath}\" \"{tempFile}\"";

            await RunProcess(_decryptFile, command);

            File.Delete(filepath);
            File.Move(tempFile, filepath);
        }

        internal static string ExtractVtt(string source)
        {
            string destination = Path.GetDirectoryName(source) + $"\\{Guid.NewGuid()}.vtt";
            FragmentedWebVttExtractor.Extract(source, destination);
            File.Delete(source);

            return destination;
        }

        private static void CreateTxtDescriptionFile(string destinationPath, string description)
        {
            string filename = destinationPath.Replace(".mp4", ".txt");
            File.WriteAllText(filename, description);
        }

        internal static async Task MergeFile(Results results)
        {
            Result<Metadata.File> file = results.GetTypeResults<Metadata.File>().FirstOrDefault();
            file.Metadata[Metadata.File.AKeys.Comment] = "Downloaded with VideoStreamingDownloader (https://github.com/VideoStreamingDownloader/VideoStreamingDownloader)";

            string command = BuildFfmpegCommand(file, results);
            try
            {
                await RunProcess(_ffmpegFile, command);
                if (Program.User.Settings.AddTxtDescription && file.Metadata.TryGetValue(Metadata.File.AKeys.Description, out string description) && !string.IsNullOrEmpty(description))
                    CreateTxtDescriptionFile(file.Path, description);
            }
            catch (Exception ex)
            {
                File.Delete(file.Path);
                throw ex;
            }
        }

        private static string ScapeArgument(string argument)
        {
            return $"\"{argument.Replace("\"", "\\\"")}\"";
        }

        private static string BuildFfmpegCommand(Result<Metadata.File> file, Results results)
        {
            Result<Metadata.Video> video = results.GetTypeResults<Metadata.Video>().FirstOrDefault();
            List<Result<Metadata.Audio>> audios = results.GetTypeResults<Metadata.Audio>();
            List<Result<Metadata.Subtitle>> Subtitles = results.GetTypeResults<Metadata.Subtitle>();

            StringBuilder sb = new StringBuilder($"-hide_banner -loglevel error -y ");

            int mapCount = 0;
            bool HasVideo = video != null;

            if (HasVideo)
            {
                sb.Append($"-i \"{video.Path}\" ");
                mapCount++;
            }

            foreach (var audio in audios)
            {
                if (!string.IsNullOrEmpty(audio.Path))
                {
                    sb.Append($"-i \"{audio.Path}\" ");
                    mapCount++;
                }
            }

            foreach (var sub in Subtitles)
            {
                sb.Append($"-i \"{sub.Path}\" ");
                mapCount++;
            }

            foreach (var kvp in file.Metadata)
            {
                if (!string.IsNullOrEmpty(kvp.Value))
                    sb.Append($"-metadata {kvp.Key}={ScapeArgument(kvp.Value)} ");
            }

            sb.Append("-c:v copy -c:a copy ");

            if (Subtitles.Count > 0)
                sb.Append("-c:s mov_text ");

            for (int i = 0; i < mapCount; i++)
            {
                sb.Append($"-map {i} ");
            }

            int audioTrack = 0;
            foreach (var audio in audios)
            {
                sb.Append($"-metadata:s:a:{audioTrack} language={audio.Metadata[Metadata.Audio.AKeys.LanguageISO]} ");
                audioTrack++;
            }

            int subTrack = 0;
            foreach (var sub in Subtitles)
            {
                sb.Append($"-metadata:s:s:{subTrack} language={sub.Metadata[Metadata.Subtitle.AKeys.LanguageISO]} ");
                subTrack++;
            }

            sb.Append($"\"{file.Path}\"");

            return sb.ToString();
        }

        internal static async Task<string> ObtainDecryptiontKey(string url, string pssh)
        {
            string wvdFile = Directory.GetFiles(_CDMsFolder).FirstOrDefault();

            if (wvdFile == null)
                throw new Exception("Missing wvd file!");

            var command = $"-wvd \"{wvdFile}\" -pssh {pssh} -lic_url {url}";
            string output = await RunProcess(_l3KeyExtractFile, command);

            var match = Regex.Match(output, "\"([^\"]*)\"");
            if (!match.Success || match.Groups.Count < 2)
                throw new Exception("Key match failed");
            return match.Groups[1].Value;
        }

        private static async Task<string> RunProcess(string file, string command)
        {
            var output = new StringBuilder();
            var error = new StringBuilder();

            using (Process p = new Process())
            {
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.FileName = file;
                p.StartInfo.Arguments = command;

                p.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        output.AppendLine(e.Data);
                };

                p.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        error.AppendLine(e.Data);
                };

                p.Start();

                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                p.WaitForExit();

                if (p.ExitCode != 0)
                {
                    throw new Exception(
                        $"Process {file} failed with exit code {p.ExitCode}.\n\n" +
                        $"Command: {command}\n\n" +
                        $"Error:\n{error}");
                }
            }

            return output.ToString();
        }
    }
}

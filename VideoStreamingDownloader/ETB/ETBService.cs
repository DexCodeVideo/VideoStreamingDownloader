using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using VideoStreamingDownloader.Common.Downloads;
using VideoStreamingDownloader.ETB.DTOs.Response;
using VideoStreamingDownloader.ETB.Media;

namespace VideoStreamingDownloader.ETB
{
    internal class ETBService
    {
        private const string InfoUrl = "https://etbon.eus/api/v1/media/{0}";
        private const string MultipleInfoUrl = "https://etbon.eus/api/v1/series/{0}";
        private const string BaseUrl = "https://etbon.eus/";
        private const string MpdUrl = "https://etbon.eus/manifests/{0}/eu/widevine/dash.mpd";

        internal string _id;
        private int _mediaType = MediaTypeCodes.None;
        private Common.Utils.Http _http;

        internal ETBService()
        {
            _mediaType = MediaTypeCodes.None;
            _http = new Common.Utils.Http("https://etbon.eus/", new Dictionary<string, string>() { { "lang", "es" } });
        }

        internal ETBService(string id) : this()
        {
            _id = id;
            _mediaType = MediaTypeCodes.Single;
        }

        internal async Task<int> IdentifyUrl(string url)
        {
            int score = 0;

            if (url.ToLower().Contains("etb"))
                score++;

            try
            {
                _id = GetId(url);
                if (!string.IsNullOrEmpty(_id))
                {
                    if (!await IsValidEpisode(_id))
                        throw new Exception("");
                    _mediaType = MediaTypeCodes.Single;
                    score++;
                }
            }
            catch { }
            try
            {
                string programId = await GetProgramId(url);
                if (!string.IsNullOrEmpty(programId))
                {
                    _mediaType = MediaTypeCodes.Multiple;
                    _id = programId;
                    score++;
                }
            }
            catch { }

            return _mediaType == MediaTypeCodes.None ? 0 : score;
        }

        private async Task<bool> IsValidEpisode(string slug)
        {
            var mediaResponse = await GetMediaResponse(slug);
            return mediaResponse?.Slug == slug;
        }

        private string GetId(string url)
        {
            string[] splitedUrl = url.Split('/');
            return splitedUrl.Last();
        }

        private async Task<string> GetProgramId(string url)
        {
            string id = GetId(url);
            var res = await GetMultipleMediaResponse(_id);
            return res.Slug;
        }

        internal async Task<Media.Options> GetMediaOptions()
        {
            string id = _id;
            MultipleMediaResponse multipleMediaResponse = null;
            FileInfos fileInfos = new FileInfos();

            if (_mediaType == MediaTypeCodes.Multiple)
            {
                multipleMediaResponse = await GetMultipleMediaResponse(_id);
                id = multipleMediaResponse.Seasons.First().Episodes.First().Slug;
                fileInfos = FileInfos.Create(multipleMediaResponse);
            }

            MediaResponse singleMediaResponse = await GetMediaResponse(id);

            if (fileInfos.Count == 0)
                fileInfos.Add(FileInfo.Create(singleMediaResponse));

            var (videos, audios, subtitles) = await GetTracks(singleMediaResponse.Slug);

            return new Media.Options()
            {
                Videos = videos,
                Audios = audios,
                Subtitles = subtitles,
                FileInfos = fileInfos,
            };
        }

        internal async Task<string> GetDecryptionKey(string pssh)
        {
            var widevineUrl = await GetWidevineUrl(_id);

            if (string.IsNullOrEmpty(widevineUrl))
                throw new Exception("Widevine URL not found");

            return await Utils.ObtainDecryptiontKey(BaseUrl + widevineUrl, pssh);
        }

        private async Task<string> GetWidevineUrl(string id)
        {
            string token = await GetEtbToken();
            MediaResponse mediaResponse = await GetMediaResponse(id, token);

            if (mediaResponse?.Manifests?.Any() == false)
            {
                Program.User.ETB.RefreshToken("");
                token = await GetEtbToken();
                mediaResponse = await GetMediaResponse(id, token);
            }

            return mediaResponse.Manifests.Where(x => x.DrmConfig.Type == "widevine").Select(x => x.DrmConfig.licenseAcquisitionURL).FirstOrDefault();
        }

        private static readonly SemaphoreSlim _etbLock = new SemaphoreSlim(1, 1);

        private async Task<string> GetEtbToken()
        {
            if (!Program.User.ETB.IsSessionExpired())
                return Program.User.ETB.Token;

            string token = string.Empty;
            await _etbLock.WaitAsync();

            if (!Program.User.ETB.IsSessionExpired())
                return Program.User.ETB.Token;

            try
            {
                token = await ObtainNewToken();

                if (string.IsNullOrEmpty(token))
                    throw new Exception("Failed to obtain new token");

                Program.User.ETB.RefreshToken(token);
            }
            finally
            {
                _etbLock.Release();
            }

            return token;
        }

        private async Task<string> ObtainNewToken()
        {
            if (string.IsNullOrEmpty(Program.User.ETB.Username) || string.IsNullOrEmpty(Program.User.ETB.Password))
                throw new Exception("ETB Username or password not set");


            string apiKey = await GetApiKey();
            await LoadSessionCookies(apiKey);
            string tempToken = await FirstLogin(apiKey);
            return await SecondLogin(apiKey, tempToken);

        }

        private async Task LoadSessionCookies(string apiKey)
        {
            string url = $"https://login.nireitb.eitb.eus/accounts.webSdkBootstrap?apiKey={apiKey}";
            _ = await _http.Get(url).ExecuteAsStringAsync();
        }

        private async Task<string> GetApiKey()
        {
            var response = await _http.Get("https://etbon.eus/api/v1/application").DeserializeAsync<ApplicationResponse>();

            if (string.IsNullOrEmpty(response?.Sso_api_key))
                throw new Exception("API key not found in the response");

            return response.Sso_api_key;
        }

        private async Task<string> FirstLogin(string apiKey)
        {
            var formData = new Dictionary<string, string>
            {
                { "loginID", Program.User.ETB.Username },
                { "password", Program.User.ETB.Password },
                { "authMode", "cookie" },
                { "loginMode", "standard" },
                { "sessionExpiration", "31536000" },
                { "targetEnv", "jssdk" },
                { "APIKey", apiKey }
            };

            var response = await _http.Post("https://login.nireitb.eitb.eus/accounts.login").WithFromData(formData).DeserializeAsync<FirstLoginResponse>();
            return response.SessionInfo.Login_token;
        }

        private async Task<string> SecondLogin(string apiKey, string tempToken)
        {
            var formData = new Dictionary<string, string>
            {
                { "login_token", tempToken },
                { "authMode", "Cookie" },
                { "APIKey", apiKey },
                { "expiration", "15552000" },
                { "fields", "emails, profile, locale, verifiedTimestamp, data.addresses, data.externalIdCloud" }
            };

            var response = await _http.Post("https://login.nireitb.eitb.eus/accounts.getJWT").WithFromData(formData).DeserializeAsync<SecondLoginResponse>();
            return response.Id_token;
        }

        private async Task<MediaResponse> GetMediaResponse(string id, string token = "")
        {
            string url = string.Format(InfoUrl, id);
            return await _http.Get(url).WithCookie("token", token).DeserializeAsync<MediaResponse>();
        }

        private async Task<MultipleMediaResponse> GetMultipleMediaResponse(string id)
        {
            string url = string.Format(MultipleInfoUrl, id);
            return await _http.Get(url).DeserializeAsync<MultipleMediaResponse>();
        }

        private async Task<(Tracks.Video, Tracks.Audio, Tracks.Subtitle)> GetTracks(string id)
        {
            string url = string.Format(MpdUrl, id);

            string mpdFile = await _http.Get(url).ExecuteAsStringAsync();

            XDocument doc = XDocument.Parse(mpdFile);

            var period = doc.Descendants(doc.Root.Name.Namespace + "Period").Where(v => v.Attribute("id").Value == "1").First();
            var res = period.Descendants(doc.Root.Name.Namespace + "AdaptationSet");

            var baseVideo = res.Where(x => x.Attribute("contentType")?.Value == "video");
            var baseAudio = res.Where(x => x.Attribute("contentType")?.Value == "audio");
            var baseSubtitles = res.Where(x => x.Attribute("mimeType")?.Value.StartsWith("text") == true);

            var pssh = GetPssh(baseVideo.Descendants(doc.Root.Name.Namespace + "ContentProtection"));
            var baseUrl = period.Descendants(doc.Root.Name.Namespace + "BaseURL").First().Value;

            return
            (
                Tracks.Video.Create(baseUrl, baseVideo.Descendants(doc.Root.Name.Namespace + "Representation"), pssh),
                Tracks.Audio.Create(baseUrl, doc, baseAudio),
                Tracks.Subtitle.Create(doc, baseSubtitles)
            );
        }

        private string GetPssh(IEnumerable<XElement> docs)
        {
            foreach (XElement element in docs)
            {
                if (element.FirstNode is XElement node)
                    return node.Value;
            }

            return string.Empty;
        }

        private class MediaTypeCodes
        {
            internal const int None = 0;
            internal const int Single = 1;
            internal const int Multiple = 2;
        }
    }
}

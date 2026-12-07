using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Text.Json.Serialization;
using VideoStreamingDownloader.Common.Utils;

namespace VideoStreamingDownloader.Common.User
{
    internal class ETB
    {
        [JsonInclude]
        internal string Username { get; private set; } = "";
        [JsonInclude]
        internal string Password { get; private set; } = "";
        [JsonInclude]
        internal string Token { get; private set; } = "";

        static JsonFileManager<ETB> _jsonFileManager = new JsonFileManager<ETB>(Path.Combine(Program.UserDataDirectory, "ETB.json"));

        static internal ETB Get()
        {
            return _jsonFileManager.Load();
        }

        internal void Save(string username, string password)
        {
            Username = username;
            Password = password;

            _jsonFileManager.Save(this);
        }

        internal void RefreshToken(string token)
        {
            Token = token;
            _jsonFileManager.Save(this);
        }

        internal bool IsSessionExpired()
        {
            if (string.IsNullOrEmpty(Token))
                return true;

            return IsTokenExpired(Token);
        }

        internal bool IsTokenExpired(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
                return true;

            var jwt = handler.ReadJwtToken(token);

            return jwt.ValidTo < DateTime.UtcNow;
        }
    }
}

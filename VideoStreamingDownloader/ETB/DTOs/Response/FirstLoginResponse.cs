namespace VideoStreamingDownloader.ETB.DTOs.Response
{
    internal class FirstLoginResponse
    {
        public SessionInfo SessionInfo { get; set; }
    }

    internal class SessionInfo
    {
        public string Login_token { get; set; }
    }
}

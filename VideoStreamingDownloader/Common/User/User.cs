namespace VideoStreamingDownloader.Common.User
{
    internal class User
    {
        internal Settings Settings { get; private set; } = Settings.Get();
        internal ETB ETB { get; private set; } = ETB.Get();
    }
}

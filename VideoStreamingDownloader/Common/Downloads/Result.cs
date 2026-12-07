using System.Collections.Generic;
using System.Linq;

namespace VideoStreamingDownloader.Common.Downloads
{
    internal class Results : List<Result<Metadata.Base>>
    {
        internal List<Result<G>> GetTypeResults<G>() where G : Metadata.Base
        {
            return this
            .Where(r => r.Metadata is G)
            .Select(r => new Result<G>((G)r.Metadata, r.Path))
            .ToList();
        }
    }

    internal class Result<T> where T : Metadata.Base
    {
        internal string Path { get; private set; }
        internal T Metadata { get; private set; }

        internal Result(T metadata, string path)
        {
            this.Metadata = metadata;
            this.Path = path;
        }
    }


}

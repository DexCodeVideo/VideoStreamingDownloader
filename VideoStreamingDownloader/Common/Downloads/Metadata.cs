using System;
using System.Collections.Generic;
using System.Linq;

namespace VideoStreamingDownloader.Common.Downloads
{
    internal class Metadata
    {
        internal class File : Base
        {
            internal File(string title, string description)
            {
                this[AKeys.Title] = title;
                this[AKeys.Description] = description;
            }

            protected override IReadOnlyCollection<string> AllowedKeys => new HashSet<string>
            {
                AKeys.Title,
                AKeys.Comment,
                AKeys.Description
            };

            internal static class AKeys
            {
                internal const string Title = "title";
                internal const string Comment = "comment";
                internal const string Description = "description";
            }
        }

        internal class Video : Base
        {
            protected override IReadOnlyCollection<string> AllowedKeys => new HashSet<string> { };
        }

        internal class Audio : Base
        {
            internal Audio(string languageISO)
            {
                this[AKeys.LanguageISO] = languageISO;
            }

            protected override IReadOnlyCollection<string> AllowedKeys => new HashSet<string>
            {
                AKeys.LanguageISO
            };

            internal static class AKeys
            {
                internal const string LanguageISO = "languageISO";
            }
        }

        internal class Subtitle : Base
        {
            internal Subtitle(string languageISO)
            {
                this[AKeys.LanguageISO] = languageISO;
            }

            protected override IReadOnlyCollection<string> AllowedKeys => new HashSet<string>
            {
                AKeys.LanguageISO
            };

            internal static class AKeys
            {
                internal const string LanguageISO = "languageISO";
            }
        }

        internal abstract class Base : IDictionary<string, string>
        {
            protected abstract IReadOnlyCollection<string> AllowedKeys { get; }

            private readonly Dictionary<string, string> _metadata = new Dictionary<string, string>();

            private bool ValidateKey(string key)
            {
                bool isValid = AllowedKeys.Contains(key);

                if (!isValid)
                    Program.LoggerService.LogError($"Invalid metadata key: {key}");

                return isValid;
            }

            public string this[string key]
            {
                get => _metadata[key];
                set
                {
                    if (ValidateKey(key))
                        _metadata[key] = value;
                }
            }

            public ICollection<string> Keys => _metadata.Keys;
            public ICollection<string> Values => _metadata.Values;
            public int Count => _metadata.Count;
            public bool IsReadOnly => false;

            public void Add(string key, string value)
            {
                if (ValidateKey(key))
                    _metadata.Add(key, value);
            }

            public bool ContainsKey(string key) => _metadata.ContainsKey(key);
            public bool Remove(string key) => _metadata.Remove(key);
            public bool TryGetValue(string key, out string value) =>
                _metadata.TryGetValue(key, out value);

            public void Add(KeyValuePair<string, string> item) =>
                Add(item.Key, item.Value);

            public void Clear() => _metadata.Clear();

            public bool Contains(KeyValuePair<string, string> item) =>
                ((IDictionary<string, string>)_metadata).Contains(item);

            public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) =>
                ((IDictionary<string, string>)_metadata).CopyTo(array, arrayIndex);

            public bool Remove(KeyValuePair<string, string> item) =>
                ((IDictionary<string, string>)_metadata).Remove(item);

            public IEnumerator<KeyValuePair<string, string>> GetEnumerator() =>
                _metadata.GetEnumerator();

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() =>
                GetEnumerator();
        }
    }
}

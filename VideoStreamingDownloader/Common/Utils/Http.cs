using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace VideoStreamingDownloader.Common.Utils
{
    internal class Http
    {
        private HttpClient _httpClient;
        private CookieContainer _cookieContainer;

        internal HttpClient Client => _httpClient;
        internal CookieContainer CookieContainer => _cookieContainer;

        internal Http()
        {
            _httpClient = new HttpClient();
        }

        internal Http(string url, Dictionary<string, string> cookies)
        {
            _cookieContainer = new CookieContainer();

            foreach (var cookie in cookies)
                _cookieContainer.Add(new Uri("https://etbon.eus"), new Cookie(cookie.Key, cookie.Value));

            var handler = new HttpClientHandler
            {
                CookieContainer = _cookieContainer,
                UseCookies = true
            };

            _httpClient = new HttpClient(handler);
        }

        internal void AddCookies(string url, Dictionary<string, string> cookies)
        {
            foreach (var cookie in cookies)
                _cookieContainer.Add(new Uri(url), new Cookie(cookie.Key, cookie.Value));
        }

        //internal async Task<T> GetRequestDeserializedResponse<T>(string url)
        //{
        //    string json = await GetRequestStringResponse(url);
        //    return Json.Deserialize<T>(json);
        //}

        //internal async Task<string> GetRequestStringResponse(string url)
        //{
        //    var response = await _httpClient.GetAsync(url);
        //    return await response.Content.ReadAsStringAsync();
        //}

        //internal async Task<byte[]> GetRequestByteArrayResponse(string url)
        //{
        //    var response = await _httpClient.GetAsync(url);

        //    if (!response.IsSuccessStatusCode)
        //        return null;

        //    return await response.Content.ReadAsByteArrayAsync();
        //}

        //internal async Task<T> PostRequestFormData<T>(string url, Dictionary<string, string> formData)
        //{
        //    string json = await PostRequestFormData(url, formData);
        //    return Json.Deserialize<T>(json);
        //}

        //internal async Task<string> PostRequestFormData(string url, Dictionary<string, string> formData)
        //{
        //    var content = new MultipartFormDataContent();

        //    foreach (var item in formData)
        //        content.Add(new StringContent(item.Value), item.Key);

        //    var response = await _httpClient.PostAsync(url, content);
        //    response.EnsureSuccessStatusCode();

        //    return await response.Content.ReadAsStringAsync();
        //}

        internal HttpRequestBuilder Get(string url)
        {
            return new HttpRequestBuilder(this, url, HttpMethod.Get);
        }

        internal HttpRequestBuilder Post(string url)
        {
            return new HttpRequestBuilder(this, url, HttpMethod.Post);
        }
    }

    internal class HttpRequestBuilder
    {
        private readonly Http _http;
        private readonly string _url;
        private readonly HttpMethod _method;
        private readonly Dictionary<string, string> _cookies = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _formData = new Dictionary<string, string>();

        internal HttpRequestBuilder(Http http, string url, HttpMethod httpMethod)
        {
            _http = http;
            _url = url;
            _method = httpMethod;
        }

        internal HttpRequestBuilder WithCookie(string name, string value)
        {
            _cookies[name] = value;
            return this;
        }

        internal HttpRequestBuilder WithFromData(Dictionary<string, string> formData)
        {
            foreach (var item in formData)
                _formData[item.Key] = item.Value;

            return this;
        }

        internal async Task<string> ExecuteAsStringAsync()
        {
            using (var request = new HttpRequestMessage(_method, _url))
            {
                if (_cookies.Count > 0)
                    _http.AddCookies(_url, _cookies);

                if (_formData.Count > 0)
                    AddFormData(request);

                using (var response = await _http.Client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
            }
        }

        internal async Task<byte[]> ExecuteAsByteArrayAsync()
        {
            using (var request = new HttpRequestMessage(_method, _url))
            {
                if (_cookies.Count > 0)
                    _http.AddCookies(_url, _cookies);

                if (_formData.Count > 0)
                    AddFormData(request);

                using (var response = await _http.Client.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return null;

                    return await response.Content.ReadAsByteArrayAsync();
                }
            }
        }

        internal async Task<T> DeserializeAsync<T>()
        {
            string json = await ExecuteAsStringAsync();
            return Json.Deserialize<T>(json);
        }

        private void AddFormData(HttpRequestMessage request)
        {
            var content = new MultipartFormDataContent();

            foreach (var item in _formData)
                content.Add(new StringContent(item.Value), item.Key);

            request.Content = content;
        }
    }
}

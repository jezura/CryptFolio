using System;
using System.Net.Http;

namespace ReactAPI.Helper
{
    public class CoingeckoAPIConsumer
    {
        public HttpClient Initial()
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://api.coingecko.com/api/v3/");
            return client;
        }

    }
}
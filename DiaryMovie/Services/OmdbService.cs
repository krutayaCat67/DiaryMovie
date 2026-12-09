using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Printing;
using System.Text;
using System.Windows.Documents;

namespace DiaryMovie.Services
{
    // работа со сторонним сайтом запрос через Http and API

    public class OmdbService
    {
        private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(10)};
        private const string ApiKey = "cf2357b4"; //мой апи

        //формирование запроса по правилам обрезка пробелов избеэание опасных символов
        public string BuildSearchUrl(string title)
        {
            string safetitle = Uri.EscapeDataString(title.Trim());
            return $"https://www.omdbapi.com/?apikey={ApiKey}&type=movie&s={safetitle}";
        }
        //фсинхронность чтобы избежать зависания
        public async Task<string> SearchRawAsync(string title)
        {
            //проверка на нулевое значение или пробел 
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название фильма не должно быть пустым");

            string url = BuildSearchUrl(title);

            return await _http.GetStringAsync(url);
        }
    }
}

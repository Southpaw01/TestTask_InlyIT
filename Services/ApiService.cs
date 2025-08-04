using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TestTask_InlyIT_WPF.Model;

public class ApiService
{
    private readonly HttpClient _client;
    private const string ApiKey = "7408efa0-9643-49ec-a0ce-130236fa1c73";
    private int pagesToFetch = 5;

    public ApiService()
    {
        _client = new HttpClient();
        _client.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<List<Movie>> GetMoviesAsync(int startPage = 1)
    {
        var allMovies = new List<Movie>();

        for (int i = 0; i < pagesToFetch; i++)
        {
            int currentPage = startPage + i;

            var response = await _client.GetAsync($"https://kinopoiskapiunofficial.tech/api/v2.2/films?page={currentPage}");
            Debug.WriteLine($"API Request Page {currentPage}: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
                break;

            var json = await response.Content.ReadAsStringAsync();
            Debug.WriteLine($"Result: {json}");
            var result = JsonConvert.DeserializeObject<TopMoviesResponse>(json);

            if (result?.Films == null || result.Films.Count == 0)
                break;

            allMovies.AddRange(result.Films);
        }

        return allMovies;
    }

    public async Task<FiltersResponse> GetFiltersAsync()
    {
        var response = await _client.GetAsync("https://kinopoiskapiunofficial.tech/api/v2.2/films/filters");

        if (!response.IsSuccessStatusCode)
            throw new Exception("Не удалось получить фильтры");

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<FiltersResponse>(json);
    }

    private class TopMoviesResponse
    {
        [JsonProperty("items")]
        public List<Movie> Films { get; set; }
    }

    public class FiltersResponse
    {
        [JsonProperty("genres")]
        public List<Genre> Genres { get; set; }

        [JsonProperty("countries")]
        public List<Country> Countries { get; set; }
    }
}

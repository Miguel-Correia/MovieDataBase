using System.Net.Http.Headers;
using System.Text.Json;
using MovieDataBase.Models;

namespace MovieDataBase.Services;

public sealed class TmdbConfigurationException(string message) : Exception(message);

public sealed class TmdbApiException(string message, Exception? innerException = null)
    : Exception(message, innerException);

public class TmdbService
{
    public const string ImageBaseUrl = "https://image.tmdb.org/t/p/w500";

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public TmdbService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _httpClient.BaseAddress ??= new Uri("https://api.themoviedb.org/3/");
    }

    public Task<List<MovieSummary>> GetPopularMoviesAsync() =>
        GetResultsAsync<MovieSummary>("movie/popular");

    public Task<List<MovieSummary>> SearchMoviesAsync(string query) =>
        GetResultsAsync<MovieSummary>($"search/movie?query={Uri.EscapeDataString(query)}");

    public Task<MovieDetails?> GetMovieDetailsAsync(int id) =>
        GetAsync<MovieDetails>($"movie/{id}");

    public Task<List<TvSummary>> GetPopularTvAsync() =>
        GetResultsAsync<TvSummary>("tv/popular");

    public Task<List<TvSummary>> SearchTvAsync(string query) =>
        GetResultsAsync<TvSummary>($"search/tv?query={Uri.EscapeDataString(query)}");

    public Task<TvDetails?> GetTvDetailsAsync(int id) =>
        GetAsync<TvDetails>($"tv/{id}");

    private async Task<List<T>> GetResultsAsync<T>(string endpoint)
    {
        var response = await GetAsync<TmdbSearchResult<T>>(endpoint);
        return response?.Results ?? [];
    }

    private async Task<T?> GetAsync<T>(string endpoint)
    {
        var apiKey = _configuration["Tmdb:ApiKey"];
        var bearerToken = _configuration["Tmdb:BearerToken"];

        if (string.IsNullOrWhiteSpace(apiKey) && string.IsNullOrWhiteSpace(bearerToken))
        {
            throw new TmdbConfigurationException(
                "A chave da API TMDB não está configurada.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        if (!string.IsNullOrWhiteSpace(bearerToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        }
        else
        {
            request.RequestUri = new Uri($"{endpoint}{(endpoint.Contains('?') ? '&' : '?')}api_key={Uri.EscapeDataString(apiKey!)}", UriKind.Relative);
        }

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (TaskCanceledException exception)
        {
            throw new TmdbApiException(
                "O pedido ao TMDB excedeu o tempo limite.", exception);
        }
        catch (HttpRequestException exception)
        {
            throw new TmdbApiException(
                "Não foi possível contactar a API do TMDB.", exception);
        }

        using (response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return default;
            }

            if (!response.IsSuccessStatusCode)
            {
                var message = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.Unauthorized => "A chave da API TMDB é inválida ou não está autorizada.",
                    System.Net.HttpStatusCode.Forbidden => "A API do TMDB recusou o pedido. Verifica as credenciais configuradas.",
                    System.Net.HttpStatusCode.TooManyRequests => "O limite de pedidos da API do TMDB foi atingido. Tenta novamente mais tarde.",
                    _ => "A API do TMDB devolveu um erro ao processar o pedido."
                };

                throw new TmdbApiException(message);
            }

            try
            {
                await using var content = await response.Content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (JsonException exception)
            {
                throw new TmdbApiException(
                    "A resposta recebida da API do TMDB não é válida.", exception);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using JsonPlaceholderApp.Models;

namespace JsonPlaceholderApp.Services
{
    public class JsonPlaceholderService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://jsonplaceholder.typicode.com/posts";

        public JsonPlaceholderService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Post>> GetPostsAsync()
        {
            try
            {
                Console.WriteLine("Realizando solicitud HTTP GET a la API...");
                Console.WriteLine($"URL: {ApiUrl}\n");

                string jsonResponse = await _httpClient.GetStringAsync(ApiUrl);

                var posts = JsonSerializer.Deserialize<List<Post>>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Post>();

                Console.WriteLine($"Datos deserializados exitosamente");
                Console.WriteLine($"Total de posts obtenidos: {posts.Count}\n");

                return posts;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de red: {ex.Message}");
                return new List<Post>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error al deserializar JSON: {ex.Message}");
                return new List<Post>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return new List<Post>();
            }
        }

        public void ShowPostsSample(List<Post> posts, int count = 3)
        {
            Console.WriteLine($"Muestra de los primeros {count} posts:");
            Console.WriteLine(new string('=', 80));

            foreach (var post in posts.Take(count))
            {
                Console.WriteLine($"ID: {post.Id} | UserID: {post.UserId}");
                Console.WriteLine($"Título: {post.Title}");
                Console.WriteLine($"Cuerpo: {post.Body.Substring(0, Math.Min(50, post.Body.Length))}...");
                Console.WriteLine(new string('-', 80));
            }
            Console.WriteLine();
        }
    }
}
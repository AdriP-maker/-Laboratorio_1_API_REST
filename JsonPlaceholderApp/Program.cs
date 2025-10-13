using System;
using System.Threading.Tasks;
using JsonPlaceholderApp.Services;

namespace JsonPlaceholderApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    ANÁLISIS INTELIGENTE CON LINQ Y OPENAI - JSONPLACEHOLDER API              ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // 1. Obtener API Key de OpenAI
            string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                Console.Write("Ingresa tu OpenAI API Key: ");
                apiKey = Console.ReadLine();
            }

            if (string.IsNullOrEmpty(apiKey))
            {
                Console.WriteLine("API Key de OpenAI es requerida.");
                return;
            }

            // 2. Cargar datos desde JSONPlaceholder
            var jsonService = new JsonPlaceholderService();
            var posts = await jsonService.GetPostsAsync();

            if (posts.Count == 0)
            {
                Console.WriteLine("❌No se pudieron obtener los datos.");
                return;
            }

            jsonService.ShowPostsSample(posts);

            // 3. Ejecutar consultas LINQ tradicionales
            var linqService = new LinqQueriesService(posts);
            linqService.ExecuteAllQueries();

            // 4. Iniciar análisis inteligente con OpenAI
            Console.WriteLine("\n");
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ANÁLISIS INTELIGENTE CON OPENAI GPT-4o-mini               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");

            var aiService = new OpenAIIntelligenceService(apiKey);

            // TAREA 1: Explicar una consulta LINQ
            string exampleQuery = "posts.Where(p => p.UserId <= 3).OrderByDescending(p => p.Body.Length).Take(5)";
            await aiService.ExplainAllLinqQueriesAsync(exampleQuery);

            // TAREA 2: Resumir resultados de una consulta
            var filteredPosts = linqService.GetFilteredPosts();
            await aiService.SummarizeResultsAsync(filteredPosts, "Posts de los primeros 3 usuarios");

            // TAREA 3: Clasificar posts en categorías
            await aiService.ClassifyPostsAsync(posts);

            // TAREA 4: Generar nuevas consultas LINQ
            var userCount = posts.Select(p => p.UserId).Distinct().Count();
            await aiService.GenerateNewLinqQueriesAsync(posts.Count, userCount);

            Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                           ANÁLISIS COMPLETADO                                 ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine("\n✨ Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using OpenAI.Chat;
using JsonPlaceholderApp.Models;

#pragma warning disable OPENAI001
namespace JsonPlaceholderApp.Services
{
    public class OpenAIIntelligenceService
    {
        private readonly ChatClient _client;

        public OpenAIIntelligenceService(string apiKey)
        {
            _client = new ChatClient(model: "gpt-4o-mini", apiKey);
        }

        // Tarea 1: Explicar todas las 20 consultas LINQ en lenguaje natural
        public async Task ExplainAllLinqQueriesAsync(string exampleQuery)
        {
            Console.WriteLine("\nTAREA 1: Explicación de las 20 Consultas LINQ");
            Console.WriteLine(new string('=', 80));

            // Diccionario con las 20 consultas y sus descripciones
            var queries = new Dictionary<int, string>
    {
        { 1, "posts.Where(p => p.UserId == 1)" },
        { 2, "posts.Where(p => p.Title.Contains(\"qui\", StringComparison.OrdinalIgnoreCase))" },
        { 3, "posts.Where(p => p.Body.Contains(\"aut\", StringComparison.OrdinalIgnoreCase))" },
        { 4, "posts.OrderBy(p => p.Title).Take(5)" },
        { 5, "posts.OrderByDescending(p => p.Id).Take(5)" },
        { 6, "posts.Take(5).Select(p => new { p.Id, p.Title })" },
        { 7, "posts.Take(5).Select(p => new { p.Title, BodyLength = p.Body.Length })" },
        { 8, "posts.GroupBy(p => p.UserId).Select(g => new { UserId = g.Key, Count = g.Count() })" },
        { 9, "posts.GroupBy(p => p.Title.Length / 10 * 10).Select(g => new { Range = $\"{g.Key}-{g.Key + 9}\", Count = g.Count() })" },
        { 10, "posts.Count()" },
        { 11, "posts.Count(p => p.UserId == 5)" },
        { 12, "posts.Average(p => p.Title.Length)" },
        { 13, "posts.Max(p => p.Body.Length)" },
        { 14, "posts.Min(p => p.Id)" },
        { 15, "posts.Select(p => p.UserId).Distinct().OrderBy(id => id)" },
        { 16, "posts.Skip(10).Take(5)" },
        { 17, "posts.Take(10)" },
        { 18, "posts.Where(p => p.UserId <= 3).OrderByDescending(p => p.Body.Length).Select(p => new { p.UserId, p.Title, BodyLength = p.Body.Length }).Take(5)" },
        { 19, "posts.GroupBy(p => p.UserId).Where(g => g.Count() > 8).Select(g => g.Key)" },
        { 20, "posts.GroupBy(p => p.UserId).Select(g => new { UserId = g.Key, TotalPosts = g.Count(), AvgTitleLength = g.Average(p => p.Title.Length), MaxBodyLength = g.Max(p => p.Body.Length) }).OrderByDescending(x => x.TotalPosts).Take(5)" }
    };

            foreach (var query in queries)
            {
                Console.WriteLine($"\nConsulta #{query.Key}:");
                Console.WriteLine(new string('-', 80));
                Console.WriteLine($"Código: {query.Value}\n");

                string prompt = $@"Explica en lenguaje natural y de forma concisa qué hace esta consulta LINQ en C#:
{query.Value}
Responde en español de forma clara y directa en máximo 2-3 líneas.";

                var messages = new List<ChatMessage>
        {
            new SystemChatMessage("Eres un experto en LINQ y C# que explica código de forma clara y concisa."),
            new UserChatMessage(prompt)
        };

                try
                {
                    ChatCompletion completion = await _client.CompleteChatAsync(messages);
                    Console.WriteLine($"Explicación: {completion.Content[0].Text}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}\n");
                }

                // Pequeña pausa entre llamadas para evitar rate limiting
                await Task.Delay(500);
            }

            Console.WriteLine(new string('=', 80));
            Console.WriteLine("\nTodas las consultas han sido explicadas\n");
        }

        // Tarea 2: Resumir resultados de consulta
        public async Task SummarizeResultsAsync(List<Post> posts, string context)
        {
            Console.WriteLine("\n TAREA 2: Resumen de Resultados");
            Console.WriteLine(new string('=', 80));
            Console.WriteLine($"Contexto: {context}");
            Console.WriteLine($"Total de posts: {posts.Count}\n");

            string postsJson = JsonSerializer.Serialize(posts.Take(5), new JsonSerializerOptions
            {
                WriteIndented = false
            });

            string prompt = $@"Analiza estos posts y proporciona un resumen ejecutivo:

Contexto: {context}
Total de posts: {posts.Count}
Muestra de datos (primeros 5):
{postsJson}

Proporciona un resumen breve que incluya:
1. Principales temas o patrones
2. Observaciones relevantes
3. Insights interesantes";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("Eres un analista de datos que resume información de forma concisa y útil."),
                new UserChatMessage(prompt)
            };

            try
            {
                ChatCompletion completion = await _client.CompleteChatAsync(messages);
                Console.WriteLine($"Resumen:\n{completion.Content[0].Text}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }

        // Tarea 3: Clasificar posts en categorías
        public async Task ClassifyPostsAsync(List<Post> posts)
        {
            Console.WriteLine("\nTAREA 3: Clasificación de Posts por Temas");
            Console.WriteLine(new string('=', 80));

            var samplePosts = posts.Take(10).Select(p => new { p.Id, p.Title, p.Body }).ToList();
            string postsJson = JsonSerializer.Serialize(samplePosts, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            string prompt = $@"Analiza estos posts y clasifícalos en categorías temáticas:

{postsJson}

Proporciona:
1. Lista de 3-5 categorías principales identificadas
2. Breve descripción de cada categoría
3. Ejemplos de posts que pertenecen a cada categoría (por ID)

Responde en español de forma estructurada.";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("Eres un experto en análisis de contenido y clasificación de textos."),
                new UserChatMessage(prompt)
            };

            try
            {
                ChatCompletion completion = await _client.CompleteChatAsync(messages);
                Console.WriteLine($"Clasificación:\n{completion.Content[0].Text}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }

        // Tarea 4: Generar nuevas consultas LINQ
        public async Task GenerateNewLinqQueriesAsync(int totalPosts, int totalUsers)
        {
            Console.WriteLine("\nTAREA 4: Generación de Nuevas Consultas LINQ");
            Console.WriteLine(new string('=', 80));

            string prompt = $@"Tenemos una colección de posts con esta estructura:
- UserId (int)
- Id (int)
- Title (string)
- Body (string)

Estadísticas:
- Total de posts: {totalPosts}
- Total de usuarios: {totalUsers}

Genera 5 consultas LINQ creativas y útiles que podrían aplicarse a estos datos.
Cada consulta debe ser diferente y resolver un caso de uso analítico interesante.

Formato de respuesta:
1. Nombre descriptivo de la consulta
2. Código LINQ en C#
3. Breve explicación del valor analítico

Responde en español.";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("Eres un experto en LINQ y análisis de datos que genera consultas útiles y creativas."),
                new UserChatMessage(prompt)
            };

            try
            {
                ChatCompletion completion = await _client.CompleteChatAsync(messages);
                Console.WriteLine($"Nuevas Consultas Sugeridas:\n{completion.Content[0].Text}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
    }
}
#pragma warning restore OPENAI001
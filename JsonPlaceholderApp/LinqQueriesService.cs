using System;
using System.Collections.Generic;
using System.Linq;
using JsonPlaceholderApp.Models;

namespace JsonPlaceholderApp.Services
{
    public class LinqQueriesService
    {
        private readonly List<Post> _posts;

        public LinqQueriesService(List<Post> posts)
        {
            _posts = posts;
        }

        // Método para obtener descripción de una consulta
        public string GetQueryDescription(int queryNumber)
        {
            var descriptions = new Dictionary<int, string>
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
                { 10, "posts.Count()" }
            };

            return descriptions.ContainsKey(queryNumber) ? descriptions[queryNumber] : "";
        }

        public void ExecuteAllQueries()
        {
            Console.WriteLine("\n EJECUTANDO 20 CONSULTAS LINQ\n");
            Console.WriteLine(new string('═', 80));

            Query01_FilterByUserId();
            Query02_FilterByKeywordInTitle();
            Query03_FilterByKeywordInBody();
            Query04_OrderByTitleAscending();
            Query05_OrderByIdDescending();
            Query06_SelectSpecificFields();
            Query07_SelectTitleAndLength();
            Query08_GroupByUserId();
            Query09_GroupByTitleLength();
            Query10_CountTotal();
            Query11_CountByUser();
            Query12_AverageTitleLength();
            Query13_MaxBodyLength();
            Query14_MinPostId();
            Query15_DistinctUserIds();
            Query16_SkipAndTake();
            Query17_TakeFirst10();
            Query18_ChainedOperations();
            Query19_NestedSubquery();
            Query20_ComplexAggregation();

            Console.WriteLine(new string('═', 80));
            Console.WriteLine("\n Todas las consultas ejecutadas exitosamente\n");
        }

        // Métodos públicos para obtener resultados específicos
        public List<Post> GetFilteredPosts()
        {
            return _posts.Where(p => p.UserId <= 3).Take(10).ToList();
        }

        public Dictionary<int, int> GetPostCountByUser()
        {
            return _posts.GroupBy(p => p.UserId)
                        .ToDictionary(g => g.Key, g => g.Count());
        }

        public List<Post> GetAllPosts()
        {
            return _posts;
        }

        // ========== CONSULTAS INDIVIDUALES ==========

        private void Query01_FilterByUserId()
        {
            Console.WriteLine("\n1️  FILTRO: Posts del usuario 1");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Where(p => p.UserId == 1).ToList();
            Console.WriteLine($"Total de posts del usuario 1: {result.Count}");
            foreach (var post in result.Take(3))
                Console.WriteLine($"   - [{post.Id}] {post.Title}");
        }

        private void Query02_FilterByKeywordInTitle()
        {
            Console.WriteLine("\n2️  FILTRO: Posts con 'qui' en el título");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Where(p => p.Title.Contains("qui", StringComparison.OrdinalIgnoreCase)).ToList();
            Console.WriteLine($"Total encontrados: {result.Count}");
            foreach (var post in result.Take(3))
                Console.WriteLine($"   - [{post.Id}] {post.Title}");
        }

        private void Query03_FilterByKeywordInBody()
        {
            Console.WriteLine("\n3️  FILTRO: Posts con 'aut' en el cuerpo");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Where(p => p.Body.Contains("aut", StringComparison.OrdinalIgnoreCase)).ToList();
            Console.WriteLine($"Total encontrados: {result.Count}");
            foreach (var post in result.Take(2))
                Console.WriteLine($"   - [{post.Id}] {post.Title}");
        }

        private void Query04_OrderByTitleAscending()
        {
            Console.WriteLine("\n4️  ORDENAMIENTO: Por título ascendente");
            Console.WriteLine(new string('-', 80));
            var result = _posts.OrderBy(p => p.Title).Take(5).ToList();
            foreach (var post in result)
                Console.WriteLine($"   - {post.Title}");
        }

        private void Query05_OrderByIdDescending()
        {
            Console.WriteLine("\n5️  ORDENAMIENTO: Por ID descendente");
            Console.WriteLine(new string('-', 80));
            var result = _posts.OrderByDescending(p => p.Id).Take(5).ToList();
            foreach (var post in result)
                Console.WriteLine($"   - ID: {post.Id} | {post.Title}");
        }

        private void Query06_SelectSpecificFields()
        {
            Console.WriteLine("\n6️  SELECCIÓN: Solo ID y Título");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Take(5).Select(p => new { p.Id, p.Title }).ToList();
            foreach (var item in result)
                Console.WriteLine($"   - [{item.Id}] {item.Title}");
        }

        private void Query07_SelectTitleAndLength()
        {
            Console.WriteLine("\n7️  SELECCIÓN: Título y longitud del cuerpo");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Take(5).Select(p => new { p.Title, BodyLength = p.Body.Length }).ToList();
            foreach (var item in result)
                Console.WriteLine($"   - {item.Title} (Longitud: {item.BodyLength})");
        }

        private void Query08_GroupByUserId()
        {
            Console.WriteLine("\n8️  AGRUPAMIENTO: Por UserID");
            Console.WriteLine(new string('-', 80));
            var result = _posts.GroupBy(p => p.UserId).Select(g => new { UserId = g.Key, Count = g.Count() }).ToList();
            foreach (var group in result.Take(5))
                Console.WriteLine($"   - Usuario {group.UserId}: {group.Count} posts");
        }

        private void Query09_GroupByTitleLength()
        {
            Console.WriteLine("\n9️  AGRUPAMIENTO: Por longitud de título (rangos)");
            Console.WriteLine(new string('-', 80));
            var result = _posts.GroupBy(p => p.Title.Length / 10 * 10)
                              .Select(g => new { Range = $"{g.Key}-{g.Key + 9}", Count = g.Count() })
                              .OrderBy(x => x.Range).ToList();
            foreach (var group in result)
                Console.WriteLine($"   - Longitud {group.Range}: {group.Count} posts");
        }

        private void Query10_CountTotal()
        {
            Console.WriteLine("\n10 AGREGACIÓN: Count - Total de posts");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"   Total de posts: {_posts.Count()}");
        }

        private void Query11_CountByUser()
        {
            Console.WriteLine("\n1️1️  AGREGACIÓN: Count por usuario específico");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"   Posts del usuario 5: {_posts.Count(p => p.UserId == 5)}");
        }

        private void Query12_AverageTitleLength()
        {
            Console.WriteLine("\n1️2️  AGREGACIÓN: Average - Longitud promedio de títulos");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"   Longitud promedio: {_posts.Average(p => p.Title.Length):F2} caracteres");
        }

        private void Query13_MaxBodyLength()
        {
            Console.WriteLine("\n1️3️  AGREGACIÓN: Max - Post con cuerpo más largo");
            Console.WriteLine(new string('-', 80));
            var maxLength = _posts.Max(p => p.Body.Length);
            var post = _posts.First(p => p.Body.Length == maxLength);
            Console.WriteLine($"   Post ID: {post.Id}");
            Console.WriteLine($"   Longitud máxima: {maxLength} caracteres");
        }

        private void Query14_MinPostId()
        {
            Console.WriteLine("\n1️4️  AGREGACIÓN: Min - ID más bajo");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"   ID mínimo: {_posts.Min(p => p.Id)}");
        }

        private void Query15_DistinctUserIds()
        {
            Console.WriteLine("\n1️5️  DISTINCT: Usuarios únicos");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Select(p => p.UserId).Distinct().OrderBy(id => id).ToList();
            Console.WriteLine($"   Total de usuarios únicos: {result.Count}");
            Console.WriteLine($"   IDs: {string.Join(", ", result)}");
        }

        private void Query16_SkipAndTake()
        {
            Console.WriteLine("\n1️6️  SKIP y TAKE: Paginación (página 3, 5 por página)");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Skip(10).Take(5).ToList();
            foreach (var post in result)
                Console.WriteLine($"   - [{post.Id}] {post.Title}");
        }

        private void Query17_TakeFirst10()
        {
            Console.WriteLine("\n1️7️  TAKE: Primeros 10 posts");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Take(10).Select(p => new { p.Id, p.Title }).ToList();
            foreach (var post in result)
                Console.WriteLine($"   - [{post.Id}] {post.Title}");
        }

        private void Query18_ChainedOperations()
        {
            Console.WriteLine("\n1️8️  ENCADENADO: Filtro + Order + Select + Take");
            Console.WriteLine(new string('-', 80));
            var result = _posts.Where(p => p.UserId <= 3).OrderByDescending(p => p.Body.Length)
                              .Select(p => new { p.UserId, p.Title, BodyLength = p.Body.Length }).Take(5).ToList();
            foreach (var item in result)
                Console.WriteLine($"   - Usuario {item.UserId}: {item.Title} ({item.BodyLength} chars)");
        }

        private void Query19_NestedSubquery()
        {
            Console.WriteLine("\n1️9️  SUBCONSULTA: Posts de usuarios con más de 8 posts");
            Console.WriteLine(new string('-', 80));
            var activeUsers = _posts.GroupBy(p => p.UserId).Where(g => g.Count() > 8).Select(g => g.Key).ToList();
            var result = _posts.Where(p => activeUsers.Contains(p.UserId)).Take(5).ToList();
            Console.WriteLine($"   Usuarios activos: {string.Join(", ", activeUsers)}");
            foreach (var post in result)
                Console.WriteLine($"   - Usuario {post.UserId}: [{post.Id}] {post.Title}");
        }

        private void Query20_ComplexAggregation()
        {
            Console.WriteLine("\n2️0️  AGREGACIÓN COMPLEJA: Estadísticas por usuario");
            Console.WriteLine(new string('-', 80));
            var result = _posts.GroupBy(p => p.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalPosts = g.Count(),
                    AvgTitleLength = g.Average(p => p.Title.Length),
                    MaxBodyLength = g.Max(p => p.Body.Length)
                }).OrderByDescending(x => x.TotalPosts).Take(5).ToList();

            Console.WriteLine($"   {"Usuario",-10} {"Posts",-10} {"Avg Title",-15} {"Max Body",-15}");
            foreach (var stat in result)
                Console.WriteLine($"   {stat.UserId,-10} {stat.TotalPosts,-10} {stat.AvgTitleLength,-15:F2} {stat.MaxBodyLength,-15}");
        }
    }
}
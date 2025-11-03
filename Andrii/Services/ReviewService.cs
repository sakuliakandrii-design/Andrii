using System.IO;
using System.Collections.Generic;

namespace YourProjectNamespace.Services
{
    public static class ReviewService
    {
        private static string FilePath = "App_Data/reviews.txt";

        public static void SaveReview(string name, string text)
        {
            Directory.CreateDirectory("App_Data"); // гарантує наявність папки
            File.AppendAllText(FilePath, $"{name}:{text}\n");
        }

        public static List<(string Name, string Text)> GetReviews()
        {
            var reviews = new List<(string, string)>();
            if (File.Exists(FilePath))
            {
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var parts = line.Split(':', 2);
                    if (parts.Length == 2)
                    {
                        reviews.Add((parts[0], parts[1]));
                    }
                }
            }
            return reviews;
        }
    }
}

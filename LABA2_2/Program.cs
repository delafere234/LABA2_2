using System;
using System.Diagnostics;
using System.Net;

class SyncHttpRequests
{
    private static readonly string[] Urls =
    {
        "https://jsonplaceholder.typicode.com/posts/1",
        "https://jsonplaceholder.typicode.com/posts/2",
        "https://jsonplaceholder.typicode.com/posts/3"
    };

    static void Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        using (WebClient client = new WebClient())
        {
            for (int i = 0; i < Urls.Length; i++)
            {
                try
                {
                    Console.WriteLine($"\nЗапрос {i + 1} → {Urls[i]}");
                    string json = client.DownloadString(Urls[i]);
                    Console.WriteLine($"JSON ответ:\n{json}");
                }
                catch (WebException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    if (ex.Response is HttpWebResponse resp)
                        Console.WriteLine($"HTTP {(int)resp.StatusCode} {resp.StatusCode}");
                    return; 
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
                    return;
                }
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"\nВсе запросы выполнены. Время: {stopwatch.ElapsedMilliseconds} мс");
    }
}
/*
using System.Threading.Tasks;

class AsyncHttpRequests
{
    private static readonly string[] Urls =
    {
        "https://jsonplaceholder.typicode.com/posts/1",
        "https://jsonplaceholder.typicode.com/posts/2",
        "https://jsonplaceholder.typicode.com/posts/3"
    };

    static async Task Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        using (HttpClient client = new HttpClient())
        {
            Task<string>[] tasks = new Task<string>[Urls.Length];
            for (int i = 0; i < Urls.Length; i++)
            {
                string url = Urls[i];
                tasks[i] = LoadJsonAsync(client, url);
            }

            try
            {
                string[] results = await Task.WhenAll(tasks);
                stopwatch.Stop();

                Console.WriteLine("\nРезультаты");
                for (int i = 0; i < results.Length; i++)
                {
                    Console.WriteLine($"\nОтвет от {Urls[i]}:");
                    Console.WriteLine(results[i]);
                }
                Console.WriteLine($"\nВсе запросы выполнены. Время: {stopwatch.ElapsedMilliseconds} мс");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при выполнении запросов: {ex.Message}");
            }
        }
    }

    static async Task<string> LoadJsonAsync(HttpClient client, string url)
    {
        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}*/
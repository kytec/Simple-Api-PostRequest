using System.Text;
using System.Text.Json;

namespace MakePostRequest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var PostData = new PostData
            {
                Name = "David",
                Age = 30,
                Address = "Osu Badu No13"
            };
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
            var json = JsonSerializer.Serialize(PostData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = client.PostAsync("posts", content).Result;

            if (response.IsSuccessStatusCode)
            {
                var responseContent = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine("Response Data: " + responseContent);
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);

            }
        }
    }
}
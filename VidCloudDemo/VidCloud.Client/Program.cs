using System;
using System.Net.Http;
using System.Threading.Tasks;
using VidCloud.Client; // Namespace defined in csproj

namespace VidCloud.Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var httpClient = new HttpClient();
            var client = new VidCloudClient(httpClient);

            Console.WriteLine("Client created successfully!");

            // Example call (commented out as we don't have real creds/url)
            // var devices = await client.GetDevicesBySubscriptionAsync();
        }
    }
}

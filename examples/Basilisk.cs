using System;
using System.Threading.Tasks;
using Zennolab.CapMonsterCloud;
using Zennolab.CapMonsterCloud.Requests;

class Program
{
    static async Task Main(string[] args)
    {
        // The API key is read from the CAPMONSTER_API_KEY environment variable
        var clientOptions = new ClientOptions
        {
            ClientKey = Environment.GetEnvironmentVariable("CAPMONSTER_API_KEY")
        };

        var cmCloudClient = CapMonsterCloudClientFactory.Create(clientOptions);

        // Basic example without a proxy
        // CapMonster Cloud uses its own proxies automatically
        var basiliskRequest = new BasiliskCustomTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-basilisk",
            WebsiteKey = "your-website-key"
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        basiliskRequest = new BasiliskCustomTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-basilisk",
            WebsiteKey = "your-website-key",
            UserAgent = "userAgentPlaceholder",

            Proxy = new ProxyContainer(
                "123.45.67.89",
                8080,
                ProxyType.Http,
                "username",
                "password"
            )
        };
        */

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var basiliskResult = await cmCloudClient.SolveAsync(basiliskRequest);

        Console.WriteLine("Solution Data: " + string.Join(", ", basiliskResult.Solution.Data));
        Console.WriteLine("Solution Headers: " + string.Join(", ", basiliskResult.Solution.Headers));
    }
}

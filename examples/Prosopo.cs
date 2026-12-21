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
        var prosopoRequest = new ProsopoTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-procaptcha",
            WebsiteKey = "your-website-key"
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        prosopoRequest = new ProsopoTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-procaptcha",
            WebsiteKey = "your-website-key",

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

        var prosopoResult = await cmCloudClient.SolveAsync(prosopoRequest);
        Console.WriteLine("Solution: " + prosopoResult.Solution.Value);
    }
}

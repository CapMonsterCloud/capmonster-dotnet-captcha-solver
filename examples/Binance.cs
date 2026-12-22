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
        var binanceRequest = new BinanceTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-binance-captcha",
            WebsiteKey = "your-website-key",
            ValidateId = "your-validate-id",
            UserAgent = "userAgentPlaceholder"
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        binanceRequest = new BinanceTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-binance-captcha",
            WebsiteKey = "your-website-key",
            ValidateId = "your-validate-id",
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

        var binanceResult = await cmCloudClient.SolveAsync(binanceRequest);
        Console.WriteLine("Solution: " + binanceResult.Solution.Value);
    }
}

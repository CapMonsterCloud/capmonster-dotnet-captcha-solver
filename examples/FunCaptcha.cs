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

        // FunCaptcha can only be solved with your own proxy
        var funcaptchaRequest = new FunCaptchaRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-funcaptcha",
            WebsiteKey = "your-website-public-key",
            Subdomain = "your-funcaptcha-api-subdomain",
            Data = "{\"blob\":\"your-blob-value\"}",
            UserAgent = "userAgentPlaceholder",

            Proxy = new ProxyContainer(
                "123.45.67.89",
                8080,
                ProxyType.Http,
                "username",
                "password"
            )
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var funcaptchaResult =
            await cmCloudClient.SolveAsync(funcaptchaRequest);

        Console.WriteLine("Solution: " + funcaptchaResult.Solution.Value);
    }
}

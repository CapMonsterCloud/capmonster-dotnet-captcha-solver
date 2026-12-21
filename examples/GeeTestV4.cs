using System;
using System.Collections.Generic;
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
        var geetestRequest = new GeeTestRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-geetest",
            Gt = "your-captcha-id",
            Version = 4,
            InitParameters = new Dictionary<string, string>
            {
                { "riskType", "slide" }
            }
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        geetestRequest = new GeeTestRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-geetest",
            Gt = "your-captcha-id",
            Version = 4,
            InitParameters = new Dictionary<string, string>
            {
                { "riskType", "slide" }
            },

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

        var geetestResult = await cmCloudClient.SolveAsync(geetestRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine("  CaptchaId:     " + geetestResult.Solution.CaptchaId);
        Console.WriteLine("  LotNumber:     " + geetestResult.Solution.LotNumber);
        Console.WriteLine("  PassToken:     " + geetestResult.Solution.PassToken);
        Console.WriteLine("  GenTime:       " + geetestResult.Solution.GenTime);
        Console.WriteLine("  CaptchaOutput: " + geetestResult.Solution.CaptchaOutput);
    }
}

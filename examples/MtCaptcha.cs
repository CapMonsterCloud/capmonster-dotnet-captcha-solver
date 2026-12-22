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
        var mtcaptchaRequest = new MTCaptchaTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-mtcaptcha",
            WebsiteKey = "your-website-key",
            Invisible = false,
            PageAction = "login",
            UserAgent = "userAgentPlaceholder"
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        mtcaptchaRequest = new MTCaptchaTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-mtcaptcha",
            WebsiteKey = "your-website-key",
            Invisible = false,
            PageAction = "login",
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

        var mtcaptchaResult = await cmCloudClient.SolveAsync(mtcaptchaRequest);
        Console.WriteLine("Solution: " + mtcaptchaResult.Solution.Value);
    }
}

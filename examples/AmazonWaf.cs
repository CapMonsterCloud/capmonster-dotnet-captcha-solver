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
        var amazonWafRequest = new AmazonWafRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-aws-waf",
            WebsiteKey = "your-website-key",
            ChallengeScript = "your-challenge-script-url",
            CaptchaScript = "your-captcha-script-url",
            Context = "your-context",
            Iv = "your-iv",

            // Use false to get ExistingToken and CaptchaVoucher.
            // Use true to get Cookies.
            CookieSolution = false
        };

        // Example with your own proxy
        // Uncomment this block if you want to use your own proxy
        /*
        amazonWafRequest = new AmazonWafRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-aws-waf",
            WebsiteKey = "your-website-key",
            ChallengeScript = "your-challenge-script-url",
            CaptchaScript = "your-captcha-script-url",
            Context = "your-context",
            Iv = "your-iv",

            // Use false to get ExistingToken and CaptchaVoucher.
            // Use true to get Cookies.
            CookieSolution = false,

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

        var amazonWafResult = await cmCloudClient.SolveAsync(amazonWafRequest);

        // For CookieSolution = false
        Console.WriteLine("ExistingToken: " + amazonWafResult.Solution.ExistingToken);
        Console.WriteLine("CaptchaVoucher: " + amazonWafResult.Solution.CaptchaVoucher);

        // For CookieSolution = true use:
        // Console.WriteLine("Cookies: " + amazonWafResult.Solution.Cookies);
    }
}

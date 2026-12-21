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

        // Proxies are not used for RecaptchaV3ProxylessRequest
        var recaptchaV3Request = new RecaptchaV3ProxylessRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-recaptcha",
            WebsiteKey = "your-website-key",
            MinScore = 0.7,
            PageAction = "your-page-action"
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var recaptchaV3Result = await cmCloudClient.SolveAsync(recaptchaV3Request);
        Console.WriteLine("Solution: " + recaptchaV3Result.Solution.Value);
    }
}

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

        var arcaptchaRequest = new ArCaptchaTaskRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-arcaptcha",
            WebsiteKey = "your-website-key",
            IsInvisible = false,
            UserAgent = "userAgentPlaceholder"
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var arcaptchaResult = await cmCloudClient.SolveAsync(arcaptchaRequest);
        Console.WriteLine("Solution: " + arcaptchaResult.Solution.Value);
    }
}

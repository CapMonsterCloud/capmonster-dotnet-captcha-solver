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

        // Proxies are not used for RecaptchaV3EnterpriseRequest
        var recaptchaV3EnterpriseRequest = new RecaptchaV3EnterpriseRequest
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-recaptcha",
            WebsiteKey = "your-website-key",
            MinScore = 0.7,
            PageAction = "your-page-action"
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var recaptchaV3EnterpriseResult = await cmCloudClient.SolveAsync(recaptchaV3EnterpriseRequest);
        Console.WriteLine("Solution: " + recaptchaV3EnterpriseResult.Solution.Value);
    }
}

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

        var fengkongcloudRequest = new FengkongCloudCustomTaskRequest(
            apiJsUrl: "https://castatic.fengkongcloud.com/pr/vX.X.X/smcp.min.js")
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-fengkongcloud",
            WebsiteKey = "your-website-key",
            UserAgent = "userAgentPlaceholder"
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var fengkongcloudResult = await cmCloudClient.SolveAsync(fengkongcloudRequest);
        Console.WriteLine("Solution: " + string.Join(", ", fengkongcloudResult.Solution.Data));
    }
}

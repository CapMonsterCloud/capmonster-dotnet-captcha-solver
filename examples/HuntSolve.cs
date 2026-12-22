using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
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

        // HUNT can only be solved with your own proxy
        var huntRequest = new HuntCustomTaskRequest(
            "https://yourwebsite.com/hd-api/external/apps/<app-hash>/api.js",
            "your-site-meta-token"
        )
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-hunt",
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

        var huntResult = await cmCloudClient.SolveAsync(huntRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                huntResult.Solution,
                Formatting.Indented
            )
        );
    }
}

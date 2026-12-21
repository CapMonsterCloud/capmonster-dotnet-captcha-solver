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

        // DataDome can only be solved with your own proxy
        var datadomeRequest = new DataDomeCustomTaskRequest(
            "your-datadome-cookie",
            "your-captcha-url",
            "new"
        )
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-datadome",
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

        var datadomeResult =
            await cmCloudClient.SolveAsync(datadomeRequest);

        Console.WriteLine("Solution: " + datadomeResult.Solution);
    }
}

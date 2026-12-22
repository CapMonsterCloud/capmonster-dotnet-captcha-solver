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

        // Imperva (Incapsula) can only be solved with your own proxy
        var impervaRequest = new ImpervaCustomTaskRequest(
            "_Incapsula_Resource?SWJIYLWA=1234567890abcdef1234567890abcdef",
            "incap_ses_1234_5678901=testSessionValue1234567890abcdef==; " +
            "visid_incap_5678901=testVisitorValue1234567890abcdef==;",
            "Built-with-the-Example-Test-Value-"
        )
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-imperva",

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

        var impervaResult =
            await cmCloudClient.SolveAsync(impervaRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                impervaResult.Solution,
                Formatting.Indented
            )
        );
    }
}

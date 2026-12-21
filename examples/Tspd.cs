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

        // TSPD can only be solved with your own proxy
        var tspdRequest = new TspdCustomTaskRequest(
            "TS386a400d029=08...010245; " +
            "TS386a400d029=08...01a06e; " +
            "TS386a400d078=08...dbb3b0c; " +
            "TSd2153684027=08...1944",
            "your_html_page_base64"
        )
        {
            WebsiteUrl = "https://yourwebsite.com/page-with-tspd",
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

        var tspdResult = await cmCloudClient.SolveAsync(tspdRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                tspdResult.Solution,
                Formatting.Indented
            )
        );
    }
}

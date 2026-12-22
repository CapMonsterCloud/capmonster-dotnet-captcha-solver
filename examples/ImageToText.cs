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

        // Proxies are not used for ImageToTextRequest
        var imageToTextRequest = new ImageToTextRequest
        {
            Body = "your_image_base64",

            // Optionally set additional parameters
            CapMonsterModule = "Yandex",
            RecognizingThreshold = 80,
            CaseSensitive = true,
            Numeric = false,
            Math = false
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var imageToTextResult =
            await cmCloudClient.SolveAsync(imageToTextRequest);

        Console.WriteLine("Solution: " + imageToTextResult.Solution.Value);
    }
}

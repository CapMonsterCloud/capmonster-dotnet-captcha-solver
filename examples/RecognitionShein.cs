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

        // Proxies are not used for RecognitionComplexImageTaskRequest
        var sheinRequest = new RecognitionComplexImageTaskRequest
        {
            ImagesBase64 = new[]
            {
                "your_image_base64"
            },

            Metadata = new RecognitionComplexImageTaskRequest.RecognitionMetadata
            {
                Task = "shein"
            }
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var result = await cmCloudClient.SolveAsync(sheinRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                result.Solution,
                Formatting.Indented
            )
        );
    }
}

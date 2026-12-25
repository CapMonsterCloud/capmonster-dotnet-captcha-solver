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
        var poizonRequest = new RecognitionComplexImageTaskRequest
        {
            // Exactly seven images: the word image, then grid cells 1-6
            // (left to right, top row first; the empty cell is included)
            ImagesBase64 = new[]
            {
                "word_image_base64",
                "cell_1_base64",
                "cell_2_base64",
                "cell_3_base64",
                "cell_4_base64",
                "cell_5_base64",
                "cell_6_base64"
            },

            Metadata = new RecognitionComplexImageTaskRequest.RecognitionMetadata
            {
                Task = "poizon_3x2"
            }
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var result = await cmCloudClient.SolveAsync(poizonRequest);

        // The solution contains "answer": an array with the number (1-6) of the matching cell,
        // available as result.Solution.Answer.NumericAnswer[0]
        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                result.Solution,
                Formatting.Indented
            )
        );
    }
}

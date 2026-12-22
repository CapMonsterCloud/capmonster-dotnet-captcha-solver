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

        // Proxies are not used for RecaptchaComplexImageTaskRequest
        var complexImageRequest = new RecaptchaComplexImageTaskRequest
        {
            ImageUrls = new[]
            {
                "your-image-url"
            },

            // Replace with your own values
            Metadata = new RecaptchaComplexImageTaskRequest.RecaptchaMetadata
            {
                Task = "Select all squares with mountains or hills",
                Grid = RecaptchaComplexImageTaskRequest
                    .RecaptchaMetadata
                    .GridSize
                    .Grid3x3
            },

            WebsiteUrl = "https://yourwebsite.com/page-with-recaptcha"
        };

        // Optionally check the balance
        var balance = await cmCloudClient.GetBalanceAsync();
        Console.WriteLine("Balance: " + balance);

        var complexImageResult =
            await cmCloudClient.SolveAsync(complexImageRequest);

        Console.WriteLine("Solution:");
        Console.WriteLine(
            JsonConvert.SerializeObject(
                complexImageResult.Solution,
                Formatting.Indented
            )
        );
    }
}

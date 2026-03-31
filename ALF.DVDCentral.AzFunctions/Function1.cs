using ALF.DVDCentral.BL.Models;
using FVTC.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ALF.DVDCentral.AzFunctions;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("InsertDirectors")]
    public async Task<IActionResult> Run1([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("Insert Director");

        ApiClient apiClient = new ApiClient("https://fvtcdp.azurewebsites.net/api/Director");

        var result = apiClient.Authenticate("bfoote", "maple");

        Director entity = new Director { FirstName = "Brain", LastName = "Foote"};

        var response = apiClient.Post<Director>(entity, "Director");
        var results = response.Content.ReadAsStringAsync().Result;

        return new OkObjectResult(result.ToString());
    }


    [Function("Function1")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}
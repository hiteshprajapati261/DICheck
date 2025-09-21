using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzureFunctionFirst;

public class CalculateSum
{
    private readonly ILogger<CalculateSum> _logger;

    public CalculateSum(ILogger<CalculateSum> logger)
    {
        _logger = logger;
    }

    [Function("CalculateSum")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {

        string suppliedCode = req.Query["code"];

        _logger.LogInformation("C# HTTP trigger function processed a request.");

        int x = int.Parse(req.Query["x"]);
        int y = int.Parse(req.Query["y"]);
        int result = x + y;

        return new OkObjectResult(result);
    }
}
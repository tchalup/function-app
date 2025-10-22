using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace FunctionApp
{
    public class HttpTrigger
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<HttpTrigger> _logger;

        public HttpTrigger(IConfiguration configuration, ILogger<HttpTrigger> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [Function("HttpTrigger")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            string externalApiKey = _configuration["ExternalApi_Key"];
            string databaseConnectionString = _configuration["Database_ConnectionString"];

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
            response.WriteString($"External API Key: {externalApiKey}, Database Connection String: {databaseConnectionString}");

            return response;
        }
    }
}

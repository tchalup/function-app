using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Xunit;

namespace FunctionApp.Tests
{
    public class HttpTriggerTests
    {
        [Fact]
        public void HttpTrigger_ShouldReturn_ConfigurationValues()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "ExternalApi_Key", "TestApiKey" },
                    { "Database_ConnectionString", "TestConnectionString" }
                })
                .Build();

            var logger = new Mock<ILogger<HttpTrigger>>().Object;
            var function = new HttpTrigger(config, logger);
            var context = new Mock<FunctionContext>();
            var request = new Mock<HttpRequestData>(context.Object);

            var response = new MockHttpResponseData(context.Object);
            request.Setup(r => r.CreateResponse()).Returns(response);

            // Act
            var result = function.Run(request.Object);

            // Assert
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            result.Body.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(result.Body);
            var body = reader.ReadToEnd();
            Assert.Equal("External API Key: TestApiKey, Database Connection String: TestConnectionString", body);
        }
    }

    public class MockHttpResponseData : HttpResponseData
    {
        public MockHttpResponseData(FunctionContext functionContext) : base(functionContext)
        {
            Body = new MemoryStream();
        }

        public override HttpStatusCode StatusCode { get; set; }
        public override HttpHeadersCollection Headers { get; set; } = new HttpHeadersCollection();
        public override Stream Body { get; set; }
        public override HttpCookies Cookies { get; }
    }
}

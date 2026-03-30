using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using StudentmanagementsystemFunctionapp.Model;
using StudentmanagementsystemFunctionapp.Services;
using System.Text.Json;
using Azure;

namespace StudentmanagementsystemFunctionapp.Functions
{
    public class UpdateStudent
    {
        private readonly IStudentService _service;

        private readonly ILogger<UpdateStudent> _logger;

        // create a constructor of Class and inject the student service and logger into it as parameters)

        public UpdateStudent(IStudentService service, ILogger<UpdateStudent> logger)
        {
            // here we are using dependency injection to inject the student service and logger 
            //into the UpdateStudent class. This allows us to use the student service to perform operations on the student data and the logger to log information about the function's execution.
            _service = service;
            _logger = logger;
        }

        [Function("UpdateStudent")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous,"Put", Route = "students/{id:guid}")] HttpRequestData req,Guid id)
        {
            _logger.LogInformation("UpdateStudent Triggered");

            // Deserialize the incoming request body to a Student object

            var updatedstudnet = await JsonSerializer.DeserializeAsync<Student>(req.Body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Validate the student object to ensure required fields are present

            if( updatedstudnet is null )
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteAsJsonAsync(new { error = "Invalid  request data." });
                return badResponse;
            }

            // here we have called UpdateAsync method of the student service to update the student with the specified ID using the data from the request body. 
            //The result of the update operation is stored in the result variable, which can be used to determine if the update was successful and to return an appropriate response to the client.
            var result = await _service.UpdateAsync(id, updatedstudnet);

            if(result is null)
            {
                var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                await notFoundResponse.WriteAsJsonAsync(new { error = $"Student {id} not found." });
                return notFoundResponse;
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }

    }
}

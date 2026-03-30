using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using StudentmanagementsystemFunctionapp.Model;
// Import the necessary namespaces for the function, including the student model and service
using StudentmanagementsystemFunctionapp.Services;
using System.Text.Json;


namespace StudentmanagementsystemFunctionapp.Functions
{
    public class CreateStudent
    {
        // Dependency injection for the student service and logger
        private readonly IStudentService _service;
        // Dependency injection for the logger 
        private readonly ILogger<CreateStudent> _logger;

        // created a construter of Class

        public CreateStudent(IStudentService service, ILogger<CreateStudent> logger)
        {
            _service = service;
            _logger = logger;
        }

        // Define the Azure Function with the appropriate trigger and route
        [Function("CreateStudent")]

        // The function is triggered by an HTTP POST request to the "students" route
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "students")] HttpRequestData req)

        {
            _logger.LogInformation("CreateStudent Triggered");

            // Deserialize the incoming request body to a Student object
            var student = await JsonSerializer.DeserializeAsync<Student>(req.Body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Validate the student object to ensure required fields are present
            if (student is null || string.IsNullOrEmpty(student.FirstName) || string.IsNullOrEmpty(student.LastName) || string.IsNullOrEmpty(student.Email))
            {
                // If validation fails, return a Bad Request response with an error message
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteAsJsonAsync(new { error = "StudentName and Email are required." });
                return badResponse;
            }
            // If validation passes, create the student using the service and return a Created response with the created student object

            var created = await _service.CreateAsync(student);
            // Return a Created response with the created student object
            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(created);
            return response;    

        }
    }
}

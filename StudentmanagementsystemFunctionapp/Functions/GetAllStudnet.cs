using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using StudentmanagementsystemFunctionapp.Services;



namespace StudentmanagementsystemFunctionapp.Functions
{
    public class GetAllStudnet
    {
        // Dependency injection for the student service and logger
        private readonly IStudentService _service;

        private readonly ILogger<GetAllStudnet> _logger;

        // created a construter of Class and inject the student service and logger into it as parameters)
        public GetAllStudnet(IStudentService service, ILogger<GetAllStudnet> logger)
        {
            _service = service;
            _logger = logger;
        }

        // Define the Azure Function with the appropriate trigger and route
        [Function("GetAllStudnet")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "students")] HttpRequestData req)
        {
            _logger.LogInformation("GetAllStudnet Triggered");

            // here we call the GetAllAsync method of the student service to retrieve all students from the database and return them in the response as JSON
            // and this method is asynchronous, so we use the await keyword to wait for the result before proceeding to create the response
            // and this getAllSync method is called from the student service which is implemented in the StudentService class and it retrieves all students from the database
            //using Entity Framework Core's ToListAsync method

            var students = await _service.GetAllAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { count = students.Count(), data = students });
            return response;
        }
    }
}

using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using StudentmanagementsystemFunctionapp.Services;

namespace StudentmanagementsystemFunctionapp.Functions
{
    public class DeleteStudent
    {
        private readonly IStudentService _service;
        private readonly ILogger<DeleteStudent> _logger;

        public DeleteStudent(IStudentService service, ILogger<DeleteStudent> logger)
        {
            _service = service;
            _logger = logger;
        }

        [Function("DeleteStudent")]
        public async Task<HttpResponseData> Run(
           [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "students/{id:guid}")] HttpRequestData req,
           Guid id)
        {
            _logger.LogInformation("DeleteStudent triggered for id: {Id}", id);

            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteAsJsonAsync(new { error = $"Student {id} not found." });
                return notFound;
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { message = $"Student {id} deleted successfully." });
            return response;
        }
    }
}


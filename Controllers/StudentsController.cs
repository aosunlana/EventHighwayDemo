// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighwayDemo.Models;
using EventHighwayDemo.Services.Students;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using RESTFulSense.Models.Attributes;

namespace EventHighwayDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : RESTFulController
    {
        private readonly IStudentService studentService;
        private const string HeaderName = "X-Highway";
        private const string HeaderValue = "1f27e3b5-2c41-4b89-9d5d-0f3c2b6f5d9a";

        public StudentsController(IStudentService studentService) =>
            this.studentService = studentService;

        [HttpPost]
        [RESTFulRestrictHeader(Name = HeaderName, Value = HeaderValue)]
        public async ValueTask<ActionResult<Student>> PostStudentAsync(Student student)
        {
            Student persistedStudent =
                await this.studentService.AddStudentAsync(student);

            return Created(value: persistedStudent);
        }
    }
}

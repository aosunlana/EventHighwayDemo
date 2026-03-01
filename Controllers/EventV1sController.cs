// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.Events.V1;
using EventHighwayDemo.Services.Events.V1;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using RESTFulSense.Models.Attributes;

namespace EventHighwayDemo.Controllers
{
    [ApiController]
    [Route("api/v1/events")]
    public class EventV1sController : RESTFulController
    {
        private readonly IEventV1Service eventV1Service;

        public EventV1sController(IEventV1Service eventV1Service) =>
            this.eventV1Service = eventV1Service;

        [HttpCustom("PUBLISH")]
        public async ValueTask<ActionResult<EventV1>> PublishEventV1Async(EventV1 eventV1)
        {
            EventV1 publishedEventV1 =
                await this.eventV1Service.PublishEventV1Async(eventV1);

            return Created(value: publishedEventV1);
        }
    }
}
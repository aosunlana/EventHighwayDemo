// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventListeners.V1;
using EventHighwayDemo.Services.EventListeners.V1;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using RESTFulSense.Models.Attributes;

namespace EventHighwayDemo.Controllers
{
    [ApiController]
    [Route("api/v1/event-listeners")]
    public class EventListenerV1sController : RESTFulController
    {
        private readonly IEventListenerV1Service eventListenerV1Service;

        public EventListenerV1sController(IEventListenerV1Service eventListenerV1Service) =>
            this.eventListenerV1Service = eventListenerV1Service;

        [HttpCustom("REGISTER")]
        public async ValueTask<ActionResult<EventListenerV1>> RegisterEventListenerV1Async(
            EventListenerV1 eventListenerV1)
        {
            EventListenerV1 registeredEventListenerV1 =
                await this.eventListenerV1Service.RegisterEventListenerV1Async(eventListenerV1);

            return Created(value: registeredEventListenerV1);
        }
    }
}

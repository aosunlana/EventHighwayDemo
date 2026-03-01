// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventAddresses.V1;
using EventHighwayDemo.Services.EventAddresses.V1;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using RESTFulSense.Models.Attributes;

namespace EventHighwayDemo.Controllers
{
    [ApiController]
    [Route("api/v1/event-addresses")]
    public class EventAddressV1sController : RESTFulController
    {
        private readonly IEventAddressV1Service eventAddressV1Service;

        public EventAddressV1sController(IEventAddressV1Service eventAddressV1Service) =>
            this.eventAddressV1Service = eventAddressV1Service;

        [HttpCustom("REGISTER")]
        public async ValueTask<ActionResult<EventAddressV1>> RegisterEventAddressV1Async(EventAddressV1 eventAddressV1)
        {
            EventAddressV1 registeredEventAddressV1 =
                await this.eventAddressV1Service.RegisterEventAddressV1Async(eventAddressV1);

            return Created(value: registeredEventAddressV1);

        }
    }
}

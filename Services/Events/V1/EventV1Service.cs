// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.Events.V1;
using EventHighwayDemo.Brokers.Events;

namespace EventHighwayDemo.Services.Events.V1
{
    internal partial class EventV1Service : IEventV1Service
    {
        private readonly IEventBroker eventBroker;

        public EventV1Service(IEventBroker eventBroker) =>
            this.eventBroker = eventBroker;

        public async ValueTask<EventV1> PublishEventV1Async(EventV1 eventV1) =>
            await this.eventBroker.PublishEventV1Async(eventV1);
    }
}

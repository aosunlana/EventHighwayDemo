// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventListeners.V1;
using EventHighwayDemo.Brokers.Events;

namespace EventHighwayDemo.Services.EventListeners.V1
{
    internal partial class EventListenerV1Service : IEventListenerV1Service
    {
        private readonly IEventBroker eventBroker;

        public EventListenerV1Service(IEventBroker eventBroker) =>
            this.eventBroker = eventBroker;

        public async ValueTask<EventListenerV1> RegisterEventListenerV1Async(EventListenerV1 eventListenerV1) =>
            await this.eventBroker.RegisterEventListenerV1Async(eventListenerV1);
    }
}

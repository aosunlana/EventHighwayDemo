// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventAddresses.V1;
using EventHighwayDemo.Brokers.Events;

namespace EventHighwayDemo.Services.EventAddresses.V1
{
    internal partial class EventAddressV1Service : IEventAddressV1Service
    {
        private readonly IEventBroker eventBroker;

        public EventAddressV1Service(IEventBroker eventBroker) =>
            this.eventBroker = eventBroker;

        public async ValueTask<EventAddressV1> RegisterEventAddressV1Async(EventAddressV1 eventAddressV1) =>
            await this.eventBroker.RegisterEventAddressV1Async(eventAddressV1);
    }
}

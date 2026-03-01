// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventAddresses.V1;

namespace EventHighwayDemo.Brokers.Events
{
    public partial class EventBroker
    {
        public async ValueTask<EventAddressV1> RegisterEventAddressV1Async(EventAddressV1 eventAddressV1) =>
            await this.eventHighwayClient.EventAddressV1s.RegisterEventAddressV1Async(eventAddressV1);
    }
}

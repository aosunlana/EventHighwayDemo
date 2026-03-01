// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventListeners.V1;

namespace EventHighwayDemo.Brokers.Events
{
    public partial class EventBroker
    {
        public async ValueTask<EventListenerV1> RegisterEventListenerV1Async(EventListenerV1 eventListenerV1) =>
            await this.eventHighwayClient.EventListenerV1s.RegisterEventListenerV1Async(eventListenerV1);
    }
}

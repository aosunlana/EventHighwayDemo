// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventListeners.V1;

namespace EventHighwayDemo.Brokers.Events
{
    public partial interface IEventBroker
    {
        ValueTask<EventListenerV1> RegisterEventListenerV1Async(EventListenerV1 eventListenerV1);
    }
}

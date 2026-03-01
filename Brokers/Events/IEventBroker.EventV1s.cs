// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.Events.V1;

namespace EventHighwayDemo.Brokers.Events
{
    public partial interface IEventBroker
    {
        ValueTask<EventV1> PublishEventV1Async(EventV1 eventV1);
    }
}

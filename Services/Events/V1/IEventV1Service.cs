// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.Events.V1;

namespace EventHighwayDemo.Services.Events.V1
{
    public interface IEventV1Service
    {
        ValueTask<EventV1> PublishEventV1Async(EventV1 eventV1);
    }
}

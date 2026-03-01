// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventListeners.V1;

namespace EventHighwayDemo.Services.EventListeners.V1
{
    public partial interface IEventListenerV1Service
    {
        ValueTask<EventListenerV1> RegisterEventListenerV1Async(EventListenerV1 eventListenerV1);
    }
}

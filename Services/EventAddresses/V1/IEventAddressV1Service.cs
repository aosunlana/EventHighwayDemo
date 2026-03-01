// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Models.Services.Foundations.EventAddresses.V1;

namespace EventHighwayDemo.Services.EventAddresses.V1
{
    public interface IEventAddressV1Service
    {
        ValueTask<EventAddressV1> RegisterEventAddressV1Async(EventAddressV1 eventAddressV1);
    }
}

// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using System.Threading.Tasks;
using EventHighway.Core.Clients.EventHighways;
using EventHighway.Core.Models.Services.Foundations.Events.V1;
using Microsoft.Extensions.Configuration;

namespace EventHighwayDemo.Brokers.Events
{
    public partial class EventBroker : IEventBroker
    {
        private readonly IConfiguration configuration;
        private readonly IEventHighwayClient eventHighwayClient;

        public EventBroker(
            IConfiguration configuration)
        {
            this.configuration = configuration;

            this.eventHighwayClient =
                new EventHighwayClient(
                    dataConnectionString: this.configuration
                        .GetValue<string>(key: "EventsConnectionStrings"));
        }

        ValueTask<EventV1> IEventBroker.PublishEventV1Async(EventV1 eventV1) =>
            this.eventHighwayClient.EventV1s.SubmitEventV1Async(eventV1);
    }
}

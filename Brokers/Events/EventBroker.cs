// ---------------------------------------------------------------------------------- 
// Copyright (c) The Standard Organization, a coalition of the Good-Hearted Engineers 
// ----------------------------------------------------------------------------------

using EventHighway.Core.Clients.EventHighways;

namespace EventHighwayDemo.Brokers.Events
{
    public class EventBroker : IEventBroker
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
                        .GetConnectionString(name: "DefaultConnection"));
        }
    }
}

using System;

namespace WorkflowCore.Providers.Azure.Models
{
    public class PersistedEvent
    {
        public string id { get; set; }

        public string EventName { get; set; }

        public string EventKey { get; set; }

        public string EventData { get; set; }

        public DateTime EventTime { get; set; }

        public bool IsProcessed { get; set; }

    }
}

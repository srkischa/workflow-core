using WorkflowCore.Interface;
using System;
using WorkflowCore.Models;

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

        public static PersistedEvent FromInstance(Event instance, IWorkflowSerializer serializer)
        {
            return new PersistedEvent
            {
                id = instance.Id,
                EventKey = instance.EventKey,
                EventName = instance.EventName,
                EventTime = instance.EventTime,
                IsProcessed = instance.IsProcessed,
                EventData = serializer.Serialize(instance.EventData),
            };
        }

        public static Event ToInstance(PersistedEvent instance, IWorkflowSerializer serializer)
        {
            return new Event
            {
                Id = instance.id,
                EventKey = instance.EventKey,
                EventName = instance.EventName,
                EventTime = instance.EventTime,
                IsProcessed = instance.IsProcessed,
                EventData = serializer.Deserialize(instance.EventData, typeof(object)),
            };
        }
    }
}

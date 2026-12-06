using System;
using Azure;
using Azure.Data.Tables;
using WorkflowCore.Interface;
using WorkflowCore.Models;

namespace WorkflowCore.Providers.Azure.Models
{
    public class EventTableEntity : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string EventName { get; set; }
        public string EventKey { get; set; }
        public string EventData { get; set; }
        public DateTime EventTime { get; set; }
        public bool IsProcessed { get; set; }

        public static EventTableEntity FromInstance(Event instance, IWorkflowSerializer serializer)
        {
            return new EventTableEntity
            {
                PartitionKey = "event",
                RowKey = instance.Id,
                EventName = instance.EventName,
                EventKey = instance.EventKey,
                EventTime = EnsureUtc(instance.EventTime),
                IsProcessed = instance.IsProcessed,
                EventData = serializer.Serialize(instance.EventData),
            };
        }

        private static DateTime EnsureUtc(DateTime dt) =>
            dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);

        public static Event ToInstance(EventTableEntity entity, IWorkflowSerializer serializer)
        {
            return new Event
            {
                Id = entity.RowKey,
                EventName = entity.EventName,
                EventKey = entity.EventKey,
                EventTime = entity.EventTime,
                IsProcessed = entity.IsProcessed,
                EventData = serializer.Deserialize(entity.EventData, typeof(object)),
            };
        }
    }
}
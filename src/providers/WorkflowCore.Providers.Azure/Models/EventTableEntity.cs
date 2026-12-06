using System;
using Azure;
using Azure.Data.Tables;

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

    }
}

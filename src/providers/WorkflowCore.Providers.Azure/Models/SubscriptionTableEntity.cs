using System;
using Azure;
using Azure.Data.Tables;

namespace WorkflowCore.Providers.Azure.Models
{
    public class SubscriptionTableEntity : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string WorkflowId { get; set; }
        public int StepId { get; set; }
        public string ExecutionPointerId { get; set; }
        public string EventName { get; set; }
        public string EventKey { get; set; }
        public DateTime SubscribeAsOf { get; set; }
        public string SubscriptionData { get; set; }
        public string ExternalToken { get; set; }
        public string ExternalWorkerId { get; set; }
        public DateTime? ExternalTokenExpiry { get; set; }

    }
}

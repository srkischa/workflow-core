using System;
using Azure;
using Azure.Data.Tables;

namespace WorkflowCore.Providers.Azure.Models
{
    public class WorkflowTableEntity : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string WorkflowDefinitionId { get; set; }
        public int Version { get; set; }
        public string Description { get; set; }
        public string Reference { get; set; }
        public string ExecutionPointers { get; set; }
        public long? NextExecution { get; set; }
        public int Status { get; set; }
        public string Data { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? CompleteTime { get; set; }

    }
}

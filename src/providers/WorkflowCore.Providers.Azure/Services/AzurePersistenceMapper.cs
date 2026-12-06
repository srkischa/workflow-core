using System;
using WorkflowCore.Interface;
using WorkflowCore.Models;
using WorkflowCore.Providers.Azure.Models;

namespace WorkflowCore.Providers.Azure.Services
{
    /// <summary>
    /// Maps workflow domain models to and from Azure storage shapes. Serialization
    /// belongs at this persistence boundary rather than on the storage DTOs.
    /// </summary>
    internal static class AzurePersistenceMapper
    {
        public static PersistedWorkflow ToPersistedWorkflow(WorkflowInstance instance, IWorkflowSerializer serializer) => new PersistedWorkflow
        {
            id = instance.Id,
            CompleteTime = instance.CompleteTime,
            CreateTime = instance.CreateTime,
            Description = instance.Description,
            NextExecution = instance.NextExecution,
            Reference = instance.Reference,
            Status = instance.Status,
            Version = instance.Version,
            WorkflowDefinitionId = instance.WorkflowDefinitionId,
            Data = serializer.Serialize(instance.Data),
            ExecutionPointers = serializer.Serialize(instance.ExecutionPointers),
        };

        public static WorkflowInstance ToWorkflowInstance(PersistedWorkflow instance, IWorkflowSerializer serializer) => new WorkflowInstance
        {
            Id = instance.id,
            CompleteTime = instance.CompleteTime,
            CreateTime = instance.CreateTime,
            Description = instance.Description,
            NextExecution = instance.NextExecution,
            Reference = instance.Reference,
            Status = instance.Status,
            Version = instance.Version,
            WorkflowDefinitionId = instance.WorkflowDefinitionId,
            Data = serializer.Deserialize(instance.Data, typeof(object)),
            ExecutionPointers = serializer.Deserialize<ExecutionPointerCollection>(instance.ExecutionPointers),
        };

        public static PersistedEvent ToPersistedEvent(Event instance, IWorkflowSerializer serializer) => new PersistedEvent
        {
            id = instance.Id,
            EventKey = instance.EventKey,
            EventName = instance.EventName,
            EventTime = instance.EventTime,
            IsProcessed = instance.IsProcessed,
            EventData = serializer.Serialize(instance.EventData),
        };

        public static Event ToEvent(PersistedEvent instance, IWorkflowSerializer serializer) => new Event
        {
            Id = instance.id,
            EventKey = instance.EventKey,
            EventName = instance.EventName,
            EventTime = instance.EventTime,
            IsProcessed = instance.IsProcessed,
            EventData = serializer.Deserialize(instance.EventData, typeof(object)),
        };

        public static PersistedSubscription ToPersistedSubscription(EventSubscription instance, IWorkflowSerializer serializer) => new PersistedSubscription
        {
            id = instance.Id,
            EventKey = instance.EventKey,
            EventName = instance.EventName,
            ExecutionPointerId = instance.ExecutionPointerId,
            ExternalToken = instance.ExternalToken,
            ExternalTokenExpiry = instance.ExternalTokenExpiry,
            ExternalWorkerId = instance.ExternalWorkerId,
            StepId = instance.StepId,
            SubscribeAsOf = instance.SubscribeAsOf,
            WorkflowId = instance.WorkflowId,
            SubscriptionData = serializer.Serialize(instance.SubscriptionData),
        };

        public static EventSubscription ToEventSubscription(PersistedSubscription instance, IWorkflowSerializer serializer) => new EventSubscription
        {
            Id = instance.id,
            EventKey = instance.EventKey,
            EventName = instance.EventName,
            ExecutionPointerId = instance.ExecutionPointerId,
            ExternalToken = instance.ExternalToken,
            ExternalTokenExpiry = instance.ExternalTokenExpiry,
            ExternalWorkerId = instance.ExternalWorkerId,
            StepId = instance.StepId,
            SubscribeAsOf = instance.SubscribeAsOf,
            WorkflowId = instance.WorkflowId,
            SubscriptionData = serializer.Deserialize(instance.SubscriptionData, typeof(object)),
        };

        public static WorkflowTableEntity ToWorkflowTableEntity(WorkflowInstance instance, IWorkflowSerializer serializer) => new WorkflowTableEntity
        {
            PartitionKey = "workflow",
            RowKey = instance.Id,
            WorkflowDefinitionId = instance.WorkflowDefinitionId,
            Version = instance.Version,
            Description = instance.Description,
            Reference = instance.Reference,
            NextExecution = instance.NextExecution,
            Status = (int)instance.Status,
            CreateTime = EnsureUtc(instance.CreateTime),
            CompleteTime = instance.CompleteTime.HasValue ? EnsureUtc(instance.CompleteTime.Value) : (DateTime?)null,
            Data = serializer.Serialize(instance.Data),
            ExecutionPointers = serializer.Serialize(instance.ExecutionPointers),
        };

        public static WorkflowInstance ToWorkflowInstance(WorkflowTableEntity entity, IWorkflowSerializer serializer) => new WorkflowInstance
        {
            Id = entity.RowKey,
            WorkflowDefinitionId = entity.WorkflowDefinitionId,
            Version = entity.Version,
            Description = entity.Description,
            Reference = entity.Reference,
            NextExecution = entity.NextExecution,
            Status = (WorkflowStatus)entity.Status,
            CreateTime = entity.CreateTime,
            CompleteTime = entity.CompleteTime,
            Data = serializer.Deserialize(entity.Data, typeof(object)),
            ExecutionPointers = serializer.Deserialize<ExecutionPointerCollection>(entity.ExecutionPointers),
        };

        public static EventTableEntity ToEventTableEntity(Event instance, IWorkflowSerializer serializer) => new EventTableEntity
        {
            PartitionKey = "event",
            RowKey = instance.Id,
            EventName = instance.EventName,
            EventKey = instance.EventKey,
            EventTime = EnsureUtc(instance.EventTime),
            IsProcessed = instance.IsProcessed,
            EventData = serializer.Serialize(instance.EventData),
        };

        public static Event ToEvent(EventTableEntity entity, IWorkflowSerializer serializer) => new Event
        {
            Id = entity.RowKey,
            EventName = entity.EventName,
            EventKey = entity.EventKey,
            EventTime = entity.EventTime,
            IsProcessed = entity.IsProcessed,
            EventData = serializer.Deserialize(entity.EventData, typeof(object)),
        };

        public static SubscriptionTableEntity ToSubscriptionTableEntity(EventSubscription instance, IWorkflowSerializer serializer) => new SubscriptionTableEntity
        {
            PartitionKey = "subscription",
            RowKey = instance.Id,
            WorkflowId = instance.WorkflowId,
            StepId = instance.StepId,
            ExecutionPointerId = instance.ExecutionPointerId,
            EventName = instance.EventName,
            EventKey = instance.EventKey,
            SubscribeAsOf = EnsureUtc(instance.SubscribeAsOf),
            ExternalToken = instance.ExternalToken,
            ExternalWorkerId = instance.ExternalWorkerId,
            ExternalTokenExpiry = instance.ExternalTokenExpiry.HasValue ? EnsureUtc(instance.ExternalTokenExpiry.Value) : (DateTime?)null,
            SubscriptionData = serializer.Serialize(instance.SubscriptionData),
        };

        public static EventSubscription ToEventSubscription(SubscriptionTableEntity entity, IWorkflowSerializer serializer) => new EventSubscription
        {
            Id = entity.RowKey,
            WorkflowId = entity.WorkflowId,
            StepId = entity.StepId,
            ExecutionPointerId = entity.ExecutionPointerId,
            EventName = entity.EventName,
            EventKey = entity.EventKey,
            SubscribeAsOf = entity.SubscribeAsOf,
            ExternalToken = entity.ExternalToken,
            ExternalWorkerId = entity.ExternalWorkerId,
            ExternalTokenExpiry = entity.ExternalTokenExpiry,
            SubscriptionData = serializer.Deserialize(entity.SubscriptionData, typeof(object)),
        };

        private static DateTime EnsureUtc(DateTime value) =>
            value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}

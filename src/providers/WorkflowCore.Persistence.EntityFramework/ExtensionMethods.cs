using WorkflowCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using WorkflowCore.Models;
using WorkflowCore.Persistence.EntityFramework.Models;

namespace WorkflowCore.Persistence.EntityFramework
{
    internal static class ExtensionMethods
    {
        internal static PersistedWorkflow ToPersistable(this WorkflowInstance instance, IWorkflowSerializer serializer, PersistedWorkflow persistable = null)
        {
            if (persistable == null)
                persistable = new PersistedWorkflow();

            persistable.Data = serializer.Serialize(instance.Data);
            persistable.Description = instance.Description;
            persistable.Reference = instance.Reference;
            persistable.InstanceId = new Guid(instance.Id);
            persistable.NextExecution = instance.NextExecution;
            persistable.Version = instance.Version;
            persistable.WorkflowDefinitionId = instance.WorkflowDefinitionId;
            persistable.Status = instance.Status;
            persistable.CreateTime = instance.CreateTime;
            persistable.CompleteTime = instance.CompleteTime;

            foreach (var ep in instance.ExecutionPointers)
            {
                var persistedEP = persistable.ExecutionPointers.FindById(ep.Id);

                if (persistedEP == null)
                {
                    persistedEP = new PersistedExecutionPointer();
                    persistedEP.Id = ep.Id ?? Guid.NewGuid().ToString();
                    persistable.ExecutionPointers.Add(persistedEP);
                }

                persistedEP.StepId = ep.StepId;
                persistedEP.Active = ep.Active;
                persistedEP.SleepUntil = ep.SleepUntil;
                persistedEP.PersistenceData = serializer.Serialize(ep.PersistenceData);
                persistedEP.StartTime = ep.StartTime;
                persistedEP.EndTime = ep.EndTime;
                persistedEP.StepName = ep.StepName;
                persistedEP.RetryCount = ep.RetryCount;
                persistedEP.PredecessorId = ep.PredecessorId;
                persistedEP.ContextItem = serializer.Serialize(ep.ContextItem);
                persistedEP.Children = string.Empty;

                foreach (var child in ep.Children)
                    persistedEP.Children += child + ";";

                persistedEP.EventName = ep.EventName;
                persistedEP.EventKey = ep.EventKey;
                persistedEP.EventPublished = ep.EventPublished;
                persistedEP.EventData = serializer.Serialize(ep.EventData);
                persistedEP.Outcome = serializer.Serialize(ep.Outcome);
                persistedEP.Status = ep.Status;

                persistedEP.Scope = string.Empty;
                foreach (var item in ep.Scope)
                    persistedEP.Scope += item + ";";

                foreach (var attr in ep.ExtensionAttributes)
                {
                    var persistedAttr = persistedEP.ExtensionAttributes.FirstOrDefault(x => x.AttributeKey == attr.Key);
                    if (persistedAttr == null)
                    {
                        persistedAttr = new PersistedExtensionAttribute();
                        persistedEP.ExtensionAttributes.Add(persistedAttr);
                    }

                    persistedAttr.AttributeKey = attr.Key;
                    persistedAttr.AttributeValue = serializer.Serialize(attr.Value);
                }
            }

            return persistable;
        }

        internal static PersistedExecutionError ToPersistable(this ExecutionError instance)
        {
            var result = new PersistedExecutionError();
            result.ErrorTime = instance.ErrorTime;
            result.Message = instance.Message;
            result.ExecutionPointerId = instance.ExecutionPointerId;
            result.WorkflowId = instance.WorkflowId;

            return result;
        }

        internal static PersistedSubscription ToPersistable(this EventSubscription instance, IWorkflowSerializer serializer)
        {
            PersistedSubscription result = new PersistedSubscription();
            result.SubscriptionId = new Guid(instance.Id);
            result.EventKey = instance.EventKey;
            result.EventName = instance.EventName;
            result.StepId = instance.StepId;
            result.ExecutionPointerId = instance.ExecutionPointerId;
            result.WorkflowId = instance.WorkflowId;
            result.SubscribeAsOf = DateTime.SpecifyKind(instance.SubscribeAsOf, DateTimeKind.Utc);
            result.SubscriptionData = serializer.Serialize(instance.SubscriptionData);
            result.ExternalToken = instance.ExternalToken;
            result.ExternalTokenExpiry = instance.ExternalTokenExpiry;
            result.ExternalWorkerId = instance.ExternalWorkerId;

            return result;
        }

        internal static PersistedEvent ToPersistable(this Event instance, IWorkflowSerializer serializer)
        {
            PersistedEvent result = new PersistedEvent();
            result.EventId = new Guid(instance.Id);
            result.EventKey = instance.EventKey;
            result.EventName = instance.EventName;
            result.EventTime = DateTime.SpecifyKind(instance.EventTime, DateTimeKind.Utc);
            result.IsProcessed = instance.IsProcessed;
            result.EventData = serializer.Serialize(instance.EventData);

            return result;
        }

        internal static PersistedScheduledCommand ToPersistable(this ScheduledCommand instance)
        {
            var result = new PersistedScheduledCommand();
            result.CommandName = instance.CommandName;
            result.Data = instance.Data;
            result.ExecuteTime = instance.ExecuteTime;

            return result;
        }

        private static DateTime EnsureUtc(DateTime dateTime)
        {
            if (dateTime.Kind == DateTimeKind.Local)
                return dateTime.ToUniversalTime();
            if (dateTime.Kind == DateTimeKind.Utc)
                return dateTime;
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        }

        internal static WorkflowInstance ToWorkflowInstance(this PersistedWorkflow instance, IWorkflowSerializer serializer)
        {
            WorkflowInstance result = new WorkflowInstance();
            result.Data = serializer.Deserialize(instance.Data, typeof(object));
            result.Description = instance.Description;
            result.Reference = instance.Reference;
            result.Id = instance.InstanceId.ToString();
            result.NextExecution = instance.NextExecution;
            result.Version = instance.Version;
            result.WorkflowDefinitionId = instance.WorkflowDefinitionId;
            result.Status = instance.Status;
            result.CreateTime = EnsureUtc(instance.CreateTime);
            if (instance.CompleteTime.HasValue)
                result.CompleteTime = EnsureUtc(instance.CompleteTime.Value);

            result.ExecutionPointers = new ExecutionPointerCollection(instance.ExecutionPointers.Count + 8);

            foreach (var ep in instance.ExecutionPointers)
            {
                var pointer = new ExecutionPointer();

                pointer.Id = ep.Id;
                pointer.StepId = ep.StepId;
                pointer.Active = ep.Active;

                if (ep.SleepUntil.HasValue)
                    pointer.SleepUntil = EnsureUtc(ep.SleepUntil.Value);

                pointer.PersistenceData = serializer.Deserialize(ep.PersistenceData ?? string.Empty, typeof(object));

                if (ep.StartTime.HasValue)
                    pointer.StartTime = EnsureUtc(ep.StartTime.Value);

                if (ep.EndTime.HasValue)
                    pointer.EndTime = EnsureUtc(ep.EndTime.Value);

                pointer.StepName = ep.StepName;

                pointer.RetryCount = ep.RetryCount;
                pointer.PredecessorId = ep.PredecessorId;
                pointer.ContextItem = serializer.Deserialize(ep.ContextItem ?? string.Empty, typeof(object));

                if (!string.IsNullOrEmpty(ep.Children))
                    pointer.Children = ep.Children.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();

                pointer.EventName = ep.EventName;
                pointer.EventKey = ep.EventKey;
                pointer.EventPublished = ep.EventPublished;
                pointer.EventData = serializer.Deserialize(ep.EventData ?? string.Empty, typeof(object));
                pointer.Outcome = serializer.Deserialize(ep.Outcome ?? string.Empty, typeof(object));
                pointer.Status = ep.Status;

                if (!string.IsNullOrEmpty(ep.Scope))
                    pointer.Scope = new List<string>(ep.Scope.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));

                foreach (var attr in ep.ExtensionAttributes)
                {
                    pointer.ExtensionAttributes[attr.AttributeKey] = serializer.Deserialize(attr.AttributeValue, typeof(object));
                }

                result.ExecutionPointers.Add(pointer);
            }

            return result;
        }

        internal static EventSubscription ToEventSubscription(this PersistedSubscription instance, IWorkflowSerializer serializer)
        {
            EventSubscription result = new EventSubscription();
            result.Id = instance.SubscriptionId.ToString();
            result.EventKey = instance.EventKey;
            result.EventName = instance.EventName;
            result.StepId = instance.StepId;
            result.ExecutionPointerId = instance.ExecutionPointerId;
            result.WorkflowId = instance.WorkflowId;
            result.SubscribeAsOf = EnsureUtc(instance.SubscribeAsOf);
            result.SubscriptionData = serializer.Deserialize(instance.SubscriptionData, typeof(object));
            result.ExternalToken = instance.ExternalToken;
            if (instance.ExternalTokenExpiry.HasValue)
                result.ExternalTokenExpiry = EnsureUtc(instance.ExternalTokenExpiry.Value);
            result.ExternalWorkerId = instance.ExternalWorkerId;

            return result;
        }

        internal static Event ToEvent(this PersistedEvent instance, IWorkflowSerializer serializer)
        {
            Event result = new Event();
            result.Id = instance.EventId.ToString();
            result.EventKey = instance.EventKey;
            result.EventName = instance.EventName;
            result.EventTime = EnsureUtc(instance.EventTime);
            result.IsProcessed = instance.IsProcessed;
            result.EventData = serializer.Deserialize(instance.EventData, typeof(object));

            return result;
        }

        internal static ScheduledCommand ToScheduledCommand(this PersistedScheduledCommand instance)
        {
            var result = new ScheduledCommand();
            result.CommandName = instance.CommandName;
            result.Data = instance.Data;
            result.ExecuteTime = instance.ExecuteTime;

            return result;
        }
    }
}

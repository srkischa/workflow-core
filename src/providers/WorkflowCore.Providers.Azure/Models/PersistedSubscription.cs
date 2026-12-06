using System;
using WorkflowCore.Interface;
using WorkflowCore.Models;

namespace WorkflowCore.Providers.Azure.Models
{
    public class PersistedSubscription
    {
        public string id { get; set; }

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

        public static PersistedSubscription FromInstance(EventSubscription instance, IWorkflowSerializer serializer)
        {
            return new PersistedSubscription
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
        }

        public static EventSubscription ToInstance(PersistedSubscription instance, IWorkflowSerializer serializer)
        {
            return new EventSubscription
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
        }
    }
}

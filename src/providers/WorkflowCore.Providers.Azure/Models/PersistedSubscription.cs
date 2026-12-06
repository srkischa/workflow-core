using System;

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

    }
}

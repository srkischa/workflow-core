# Persistence

## JSON serialization and dependency injection

Persistence providers use the `IWorkflowSerializer` registered with Workflow Core. The default is `SystemTextJsonWorkflowSerializer`. Register a custom implementation before `AddWorkflow` to replace it:

```csharp
services.AddSingleton<IWorkflowSerializer, MyWorkflowSerializer>();
services.AddWorkflow(options => options.UseSqlite("Data Source=database.db;", true));
```

`AddWorkflow` adds the default serializer only when no `IWorkflowSerializer` registration exists. The configured instance is passed to the built-in Entity Framework (including large-data), MongoDB, AWS DynamoDB/Kinesis, Azure Cosmos DB/Table Storage/Service Bus, and Redis providers. Core workflow data and the DSL JSON loader also use it.

`IWorkflowSerializer` exposes generic and runtime-type overloads for `Serialize` and `Deserialize`. A replacement must support the data types your workflows persist, including polymorphic values stored in `object`, abstract, or interface properties. For example, an adapter for another library can implement those four methods and be registered as `MyWorkflowSerializer` above.

The default serializer reads common Newtonsoft.Json `$type` and `$values` metadata forms to help restore existing persisted records. New writes use the default serializer's own format. MongoDB now stores `WorkflowInstance.Data` as a JSON string inside BSON; it continues to read records that used the earlier BSON document representation. Queries that inspect fields inside MongoDB workflow data may need updating. Before switching a running system to a different serializer, confirm that it can read the existing records and that all application instances use a compatible format. Back up or migrate persisted workflow data when formats are incompatible.

The default serializer resolves runtime type names embedded in persisted JSON. Keep that data trusted, or supply a custom serializer with an appropriate type allowlist for your application.

## Implementing a custom persistence provider

To implement a custom persistence provider, create a class that implements `IPersistenceProvider` interface:

```csharp
public interface IPersistenceProvider : IWorkflowRepository, ISubscriptionRepository, IEventRepository, IScheduledCommandRepository
{        
    Task PersistErrors(IEnumerable<ExecutionError> errors, CancellationToken cancellationToken = default);
    void EnsureStoreExists();
}
```

The `IPersistenceProvider` interface combines four repository interfaces:

### IWorkflowRepository
Handles workflow instance storage and retrieval:
- `CreateNewWorkflow` - Create and store a new workflow instance
- `PersistWorkflow` - Update an existing workflow instance
- `GetWorkflowInstance` - Retrieve a specific workflow instance
- `GetRunnableInstances` - Get workflow instances ready for execution

### IEventRepository  
Manages workflow events:
- `CreateEvent` - Store a new event
- `GetEvent` - Retrieve a specific event
- `GetRunnableEvents` - Get events ready for processing
- `MarkEventProcessed/Unprocessed` - Update event status

### ISubscriptionRepository
Handles event subscriptions:
- `CreateEventSubscription` - Create new event subscription
- `GetSubscriptions` - Query subscriptions for events
- `TerminateSubscription` - Remove a subscription
- `SetSubscriptionToken/ClearSubscriptionToken` - Manage subscription locking

### IScheduledCommandRepository
For future command scheduling (optional):
- `ScheduleCommand` - Schedule a command for future execution
- `ProcessCommands` - Execute scheduled commands
- `SupportsScheduledCommands` - Indicates if provider supports this feature

Once implemented, register your provider:

```csharp
services.AddWorkflow(options => 
{
    options.UsePersistence(sp => new MyCustomPersistenceProvider());
});
```

# MongoDB Persistence provider for Workflow Core

Provides support to persist workflows running on [Workflow Core](../../README.md) to a MongoDB database.

## Installing

Install the NuGet package "WorkflowCore.Persistence.MongoDB"

```
PM> Install-Package WorkflowCore.Persistence.MongoDB
```

## Usage

Use the .UseMongoDB extension method when building your service provider.

```C#
services.AddWorkflow(x => x.UseMongoDB(@"mongodb://localhost:27017", "workflow"));
```

### Configuring serialization

Workflow Core uses the dependency-injected `IWorkflowSerializer` for workflow state data. The default is `SystemTextJsonWorkflowSerializer`; to replace it, register your implementation before `AddWorkflow`:

```C#
services.AddSingleton<IWorkflowSerializer, MyWorkflowSerializer>();
services.AddWorkflow(x => x.UseMongoDB("mongodb://localhost:27017", "workflow"));
```

The MongoDB driver's `serializerTypeFilter` controls types used by BSON-native fields and legacy BSON workflow state records. It is separate from the JSON serializer:

```C#
services.AddWorkflow(x => x.UseMongoDB(
    @"mongodb://localhost:27017", 
    "workflow",
    serializerTypeFilter: type =>
        MongoDB.Bson.Serialization.Serializers.ObjectSerializer.DefaultAllowedTypes(type) || 
        type.FullName?.StartsWith("MyApp.") == true));
```

This configuration allows:
- All default MongoDB allowed types (primitives, collections, etc.)
- Types in your application namespace (e.g., `MyApp.*`)

**Important:** Configure this filter for types the MongoDB driver reads from BSON-native fields. New `WorkflowInstance.Data` values are read through `IWorkflowSerializer` and do not use this MongoDB type filter.

Example for multiple namespaces:

```C#
services.AddWorkflow(x => x.UseMongoDB(
    @"mongodb://localhost:27017", 
    "workflow",
    serializerTypeFilter: type =>
    {
        if (MongoDB.Bson.Serialization.Serializers.ObjectSerializer.DefaultAllowedTypes(type))
            return true;
            
        var fullName = type.FullName ?? "";
        return fullName.StartsWith("MyApp.") || 
               fullName.StartsWith("MyCompany.Models.") ||
               fullName.StartsWith("WorkflowCore.");
    }));
```

### State object serialization

New `WorkflowInstance.Data` values are serialized by the configured `IWorkflowSerializer` and stored as a BSON string. Existing records that stored workflow data as BSON documents continue to use the MongoDB driver's legacy deserialization path. Applications that query nested fields inside `WorkflowInstance.Data` should account for the new string representation.

Register a custom serializer before `AddWorkflow` if you need different JSON behavior. Class maps for the workflow state type do not change the new JSON string representation.

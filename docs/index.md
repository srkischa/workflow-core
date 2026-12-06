# Workflow Core

Workflow Core is a lightweight workflow engine for long-running processes with multiple tasks that need to track state. It supports pluggable persistence and concurrency providers for multi-node clusters.

This fork targets .NET 10 and .NET 11, enables nullable reference analysis, and centrally manages package versions. It uses `System.Text.Json` by default through a replaceable `IWorkflowSerializer` dependency. See the [modernization notes](../MODERNIZATION.md) for status and the [persistence guide](persistence.md) for serializer registration and compatibility details.

## Installing

Install the NuGet package "WorkflowCore"

Using nuget
```
PM> Install-Package WorkflowCore
```

Using .net cli
```
dotnet add package WorkflowCore
```

## Fluent API

Define workflows with the fluent API.

```c#
public class MyWorkflow : IWorkflow
{
    public void Build(IWorkflowBuilder<MyData> builder)
    {    
        builder
           .StartWith<Task1>()
           .Then<Task2>()
           .Then<Task3>;
    }
}
```

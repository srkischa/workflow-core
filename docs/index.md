# Workflow Core

Workflow Core is a lightweight workflow engine for long-running processes with multiple tasks that need to track state. It supports pluggable persistence and concurrency providers for multi-node clusters.

This fork is being modernized for .NET 10 and .NET 11, with .NET Standard 2.0 support being removed. The JSON migration is planned to use `System.Text.Json` by default while allowing applications to replace the serializer through dependency injection. These changes are in progress; see the [modernization notes](../MODERNIZATION.md) for status and compatibility details.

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

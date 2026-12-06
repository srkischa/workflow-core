using System;

namespace WorkflowCore.Interface
{
    /// <summary>
    /// Serializes workflow data and persisted workflow state.
    /// </summary>
    public interface IWorkflowSerializer
    {
        string Serialize<T>(T? value);

        string Serialize(object? value, Type inputType);

        T? Deserialize<T>(string? serialized);

        object? Deserialize(string? serialized, Type targetType);
    }
}

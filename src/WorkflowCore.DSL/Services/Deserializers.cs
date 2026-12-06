using System;
using SharpYaml.Serialization;
using WorkflowCore.Models.DefinitionStorage.v1;
using WorkflowCore.Services;

namespace WorkflowCore.Services.DefinitionStorage
{
    public static class Deserializers
    {
        private static Serializer yamlSerializer = new Serializer();

        private static readonly SystemTextJsonWorkflowSerializer jsonSerializer = new SystemTextJsonWorkflowSerializer();

        public static Func<string, DefinitionSourceV1> Json = (source) =>
            jsonSerializer.Deserialize<DefinitionSourceV1>(source);

        public static Func<string, DefinitionSourceV1> Yaml = (source) => yamlSerializer.DeserializeInto(source, new DefinitionSourceV1());
    }
}

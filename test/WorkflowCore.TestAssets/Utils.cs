using System;
using System.Linq;
using WorkflowCore.Services;
using System.IO;

namespace WorkflowCore.TestAssets
{
    public static class Utils
    {
        private static readonly SystemTextJsonWorkflowSerializer Serializer = new SystemTextJsonWorkflowSerializer();

        public static T DeepCopy<T>(T obj)
        {
            var serialized = Serializer.Serialize(obj);
            return Serializer.Deserialize<T>(serialized);
        }

        public static string GetTestDefinitionJson()
        {
            return File.ReadAllText("stored-definition.json");
        }

        public static string GetTestDefinitionYaml()
        {
            return File.ReadAllText("stored-definition.yaml");
        }

        public static string GetTestDefinitionDynamicJson()
        {
            return File.ReadAllText("stored-dynamic-definition.json");
        }
        public static string GetTestDefinitionDynamicYaml()
        {
            return File.ReadAllText("stored-dynamic-definition.yaml");
        }

        public static string GetTestDefinitionJsonMissingInputProperty()
        {
            return File.ReadAllText("stored-def-missing-input-property.json");
        }
    }
}


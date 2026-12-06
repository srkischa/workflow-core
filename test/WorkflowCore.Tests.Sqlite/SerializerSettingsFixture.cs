using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using WorkflowCore.Interface;
using WorkflowCore.Models;
using WorkflowCore.Persistence.EntityFramework.Models;
using WorkflowCore.Persistence.EntityFramework.Services;
using WorkflowCore.Persistence.Sqlite;
using WorkflowCore.Services;
using Xunit;

namespace WorkflowCore.Tests.Sqlite
{
    [Collection("Sqlite collection")]
    public class SerializerSettingsFixture
    {
        private readonly string _connectionString;

        public SerializerSettingsFixture(SqliteSetup setup)
        {
            _connectionString = setup.ConnectionString;
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Configured_serializer_is_used_for_persistence_and_restore(bool largeDataOptimized)
        {
            var serializer = new PrefixedWorkflowSerializer(new SystemTextJsonWorkflowSerializer());
            var subject = BuildProvider(serializer, largeDataOptimized);
            var workflowId = await subject.CreateNewWorkflow(BuildWorkflow());

            using (var db = new SqliteContextFactory(_connectionString).Build())
            {
                var persisted = db.Set<PersistedWorkflow>().AsNoTracking().Single(x => x.InstanceId == new Guid(workflowId));
                persisted.Data.Should().StartWith(PrefixedWorkflowSerializer.Marker);
            }

            var retrieved = await subject.GetWorkflowInstance(workflowId);
            retrieved.Data.Should().BeOfType<AllowedData>().Which.Value.Should().Be(7);
        }

        private IPersistenceProvider BuildProvider(IWorkflowSerializer serializer, bool largeDataOptimized)
        {
            var contextFactory = new SqliteContextFactory(_connectionString);
            IPersistenceProvider provider = largeDataOptimized
                ? new LargeDataOptimizedEntityFrameworkPersistenceProvider(contextFactory, true, false, serializer)
                : new EntityFrameworkPersistenceProvider(contextFactory, true, false, serializer);
            provider.EnsureStoreExists();
            return provider;
        }

        private static WorkflowInstance BuildWorkflow() => new WorkflowInstance
        {
            Data = new AllowedData { Value = 7 },
            Status = WorkflowStatus.Runnable,
            Version = 1,
            WorkflowDefinitionId = "serializer-settings"
        };

        public class AllowedData
        {
            public int Value { get; set; }
        }

        private sealed class PrefixedWorkflowSerializer : IWorkflowSerializer
        {
            public const string Marker = "custom:";
            private readonly IWorkflowSerializer _inner;

            public PrefixedWorkflowSerializer(IWorkflowSerializer inner)
            {
                _inner = inner;
            }

            public string Serialize<T>(T? value) => Serialize(value, typeof(T));

            public string Serialize(object? value, Type inputType) => Marker + _inner.Serialize(value, inputType);

            public T? Deserialize<T>(string? serialized) => (T?)Deserialize(serialized, typeof(T));

            public object? Deserialize(string? serialized, Type targetType)
            {
                if (serialized == null || !serialized.StartsWith(Marker, StringComparison.Ordinal))
                    throw new InvalidOperationException("The configured serializer marker is missing.");

                return _inner.Deserialize(serialized.Substring(Marker.Length), targetType);
            }
        }
    }
}

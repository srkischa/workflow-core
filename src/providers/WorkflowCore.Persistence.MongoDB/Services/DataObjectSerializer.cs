using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using WorkflowCore.Interface;

namespace WorkflowCore.Persistence.MongoDB.Services
{
    public class DataObjectSerializer : SerializerBase<object>
    {
        private readonly IWorkflowSerializer _serializer;

        public DataObjectSerializer(IWorkflowSerializer serializer)
        {
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public override object Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            if (context.Reader.CurrentBsonType == BsonType.String)
            {
                var raw = BsonSerializer.Deserialize<string>(context.Reader);
                return _serializer.Deserialize(raw, typeof(object));
            }

            // Continue reading records written by the previous BSON document serializer.
            return BsonSerializer.Deserialize(context.Reader, typeof(object));
        }

        public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, object value)
        {
            var serialized = _serializer.Serialize(value, typeof(object));
            BsonSerializer.Serialize(context.Writer, serialized);
        }
    }
}

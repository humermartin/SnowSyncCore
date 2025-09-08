using Newtonsoft.Json;
using System;

namespace SnowSyncCoreRepository.SnowConnector.JsonConverters
{
    public class ReferenceConverter : JsonConverter
    {
        public static readonly ReferenceConverter Singleton = new ReferenceConverter();

        public override bool CanConvert(Type t) => t == typeof(Reference) || t == typeof(Reference?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.String:
                case JsonToken.Date:
                    var stringValue = serializer.Deserialize<string>(reader);
                    return new Reference { String = stringValue };
                case JsonToken.StartObject:
                    var objectValue = serializer.Deserialize<SnowReference>(reader);
                    return new Reference { InternalType = objectValue };
            }
            throw new Exception("Cannot unmarshal type Reference");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            var value = (Reference)untypedValue;
            if (value.String != null)
            {
                serializer.Serialize(writer, value.String);
                return;
            }
            if (value.InternalType != null)
            {
                serializer.Serialize(writer, value.InternalType);
                return;
            }
            throw new Exception("Cannot marshal type Reference");
        }
    }
}

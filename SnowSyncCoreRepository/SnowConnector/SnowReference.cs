using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowConnector
{
    public partial struct Reference
    {
        public SnowReference InternalType;
        public string String;

        public static implicit operator Reference(SnowReference InternalType) => new Reference { InternalType = InternalType };
        public static implicit operator Reference(string String) => new Reference { String = String };
    }

    public partial class SnowReference
    {
        [JsonProperty("link")]
        public Uri Link { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }
}

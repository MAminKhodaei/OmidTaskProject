using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OmidTaskProject.Core.Entities
{
    public class MetadataValue
    {
        public string? StringValue { get; set; }
        public bool? BoolValue { get; set; }

        [JsonIgnore]
        public object? Value => BoolValue.HasValue ? (object)BoolValue.Value : (object?)StringValue;

        public static MetadataValue FromString(string s) => new MetadataValue { StringValue = s };
        public static MetadataValue FromBool(bool b) => new MetadataValue { BoolValue = b };
    }
}

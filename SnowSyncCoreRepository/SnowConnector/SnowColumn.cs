using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector.JsonConverters;
using System;

namespace SnowSyncCoreRepository.SnowConnector
{
    public partial class SnowColumn
    {
            [JsonProperty("calculation")]
            public string Calculation { get; set; }

            
            [JsonProperty("sys_updated_on")]
            public DateTimeOffset SysUpdatedOn { get; set; }

          
            [JsonProperty("reference_cascade_rule")]
            public string ReferenceCascadeRule { get; set; }

            [JsonProperty("reference")]
            public Reference Reference { get; set; }

            [JsonProperty("sys_updated_by")]
            public string SysUpdatedBy { get; set; }

           
            [JsonProperty("sys_created_on")]
            public DateTimeOffset SysCreatedOn { get; set; }

            
            [JsonProperty("element_reference")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool ElementReference { get; set; }

            [JsonProperty("sys_name")]
            public string SysName { get; set; }

            [JsonProperty("reference_key")]
            public string ReferenceKey { get; set; }

            [JsonProperty("reference_qual_condition")]
            public string ReferenceQualCondition { get; set; }

            
            [JsonProperty("dependent")]
            public string Dependent { get; set; }

            [JsonProperty("internal_type")]
            public SnowReference InternalType { get; set; }

            [JsonProperty("sys_created_by")]
            public string SysCreatedBy { get; set; }

            [JsonProperty("element")]
            public string Element { get; set; }

            [JsonProperty("max_length")]
            public string MaxLength { get; set; }

            
            [JsonProperty("delete_roles")]
            public string DeleteRoles { get; set; }

            [JsonProperty("active")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Active { get; set; }

            [JsonProperty("choice_table")]
            public string ChoiceTable { get; set; }

            [JsonProperty("foreign_database")]
            public string ForeignDatabase { get; set; }

            [JsonProperty("sys_update_name")]
            public string SysUpdateName { get; set; }

            [JsonProperty("unique")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Unique { get; set; }

            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("dependent_on_field")]
            public string DependentOnField { get; set; }

            [JsonProperty("primary")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Primary { get; set; }

            [JsonProperty("sys_policy")]
            public string SysPolicy { get; set; }

            [JsonProperty("next_element")]
            public string NextElement { get; set; }

            [JsonProperty("virtual")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Virtual { get; set; }

            [JsonProperty("widget")]
            public string Widget { get; set; }

            [JsonProperty("use_dynamic_default")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool UseDynamicDefault { get; set; }

            [JsonProperty("sizeclass")]
            public string Sizeclass { get; set; }

            [JsonProperty("mandatory")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Mandatory { get; set; }

            [JsonProperty("sys_class_name")]
            public string SysClassName { get; set; }

            [JsonProperty("sys_id")]
            public string SysId { get; set; }

            [JsonProperty("write_roles")]
            public string WriteRoles { get; set; }

            [JsonProperty("array")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Array { get; set; }

            [JsonProperty("audit")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Audit { get; set; }

            [JsonProperty("read_roles")]
            public string ReadRoles { get; set; }

            [JsonProperty("sys_scope")]
            public Reference SysScope { get; set; }

            [JsonProperty("create_roles")]
            public string CreateRoles { get; set; }

            [JsonProperty("dynamic_creation_script")]
            public string DynamicCreationScript { get; set; }

            [JsonProperty("defaultsort")]
            public string Defaultsort { get; set; }

            [JsonProperty("column_label")]
            public string ColumnLabel { get; set; }

            [JsonProperty("comments")]
            public string Comments { get; set; }

            [JsonProperty("use_reference_qualifier")]
            public string UseReferenceQualifier { get; set; }

            [JsonProperty("display")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Display { get; set; }

            [JsonProperty("reference_floats")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool ReferenceFloats { get; set; }

            [JsonProperty("default_value")]
            public string DefaultValue { get; set; }

            [JsonProperty("staged")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool Staged { get; set; }

            [JsonProperty("reference_type")]
            public string ReferenceType { get; set; }

            [JsonProperty("sys_package")]
            public Reference SysPackage { get; set; }

            [JsonProperty("attributes")]
            public string Attributes { get; set; }

            [JsonProperty("reference_qual")]
            public string ReferenceQual { get; set; }

            [JsonProperty("table_reference")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool TableReference { get; set; }

            [JsonProperty("text_index")]
            [JsonConverter(typeof(PurpleParseStringConverter))]
            public bool TextIndex { get; set; }

            [JsonProperty("function_definition")]
            public string FunctionDefinition { get; set; }
        }
}

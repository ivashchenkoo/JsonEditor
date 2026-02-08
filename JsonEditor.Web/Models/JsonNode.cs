using Newtonsoft.Json.Linq;

namespace JsonEditor.Web.Models
{
    public class JsonNode
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayValue { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public bool CollapseParent { get; set; } = false;
        public List<JsonNode> Children { get; set; } = new List<JsonNode>();
        public string NodeType { get; set; } = string.Empty; // "object", "array", "value"
    }

    public class ReplaceRequest
    {
        public string FieldName { get; set; } = string.Empty;
        public string Keyword { get; set; } = string.Empty;
        public string Replacement { get; set; } = string.Empty;
    }

    public class FilterArrayRequest
    {
        public string FieldName { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty; // "equals", "contains", "greater", "less", "notequals", "isempty", "isnotempty"
        public string Value { get; set; } = string.Empty;
    }

    public class ColumnValuesResponse
    {
        public string FieldName { get; set; } = string.Empty;
        public List<string> UniqueValues { get; set; } = new List<string>();
        public int TotalOccurrences { get; set; }
    }
}

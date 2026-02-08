using System.Collections.ObjectModel;
using System.ComponentModel;
using Newtonsoft.Json.Linq;

namespace JsonEditorMvp
{
	public class JsonNode
	{
		public string Name { get; set; }
		public JToken Token { get; set; }
		public ObservableCollection<JsonNode> Children { get; set; } = new ObservableCollection<JsonNode>();
		public bool IsEnabled { get; set; } = true;
		public bool CollapseParent { get; set; } = false;
		public JsonNode Parent { get; set; }
		public string DisplayValue { get; set; }
	}
}
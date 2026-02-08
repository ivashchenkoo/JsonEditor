using JsonEditor.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JsonEditor.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JsonEditorController : ControllerBase
    {
        [HttpPost("upload")]
        public IActionResult Upload(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded");

                using var reader = new StreamReader(file.OpenReadStream());
                string json = reader.ReadToEnd();
                JToken token = JToken.Parse(json);

                var root = BuildNode("root", token);
                return Ok(root);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("parse")]
        public IActionResult ParseJson([FromBody] string json)
        {
            try
            {
                JToken token = JToken.Parse(json);
                var root = BuildNode("root", token);
                return Ok(root);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("build")]
        public IActionResult BuildJson([FromBody] JsonNode root)
        {
            try
            {
                JToken token = BuildToken(root);
                string json = token?.ToString(Formatting.Indented) ?? "{}";
                return Ok(new { json });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("replace")]
        public IActionResult Replace([FromBody] ReplaceRequest request)
        {
            try
            {
                // This endpoint expects the tree to be sent along with replace request
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("filterarray")]
        public IActionResult FilterArray([FromBody] FilterArrayRequest request)
        {
            try
            {
                // This is handled client-side, but could be used for validation
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("columnvalues")]
        public IActionResult GetColumnValues([FromBody] JsonNode root)
        {
            try
            {
                var fieldName = Request.Query["fieldName"].ToString();
                if (string.IsNullOrEmpty(fieldName))
                    return BadRequest(new { error = "Field name is required" });

                var values = new List<string>();
                CollectFieldValues(root, fieldName, values);

                var response = new ColumnValuesResponse
                {
                    FieldName = fieldName,
                    UniqueValues = values.Distinct().OrderBy(v => v).ToList(),
                    TotalOccurrences = values.Count
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private void CollectFieldValues(JsonNode node, string fieldName, List<string> values)
        {
            if (node == null) return;

            if (node.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase))
            {
                if (node.NodeType == "value" && !string.IsNullOrEmpty(node.DisplayValue))
                {
                    values.Add(node.DisplayValue);
                }
            }

            if (node.Children != null)
            {
                foreach (var child in node.Children)
                {
                    CollectFieldValues(child, fieldName, values);
                }
            }
        }

        private JsonNode BuildNode(string name, JToken token)
        {
            var node = new JsonNode
            {
                Name = name,
                DisplayValue = GetDisplayValue(token),
                Children = new List<JsonNode>()
            };

            if (token is JObject obj)
            {
                node.NodeType = "object";
                foreach (var p in obj.Properties())
                {
                    node.Children.Add(BuildNode(p.Name, p.Value));
                }
            }
            else if (token is JArray arr)
            {
                node.NodeType = "array";
                int i = 0;
                foreach (var item in arr)
                {
                    node.Children.Add(BuildNode($"[{i++}]", item));
                }
            }
            else
            {
                node.NodeType = "value";
            }

            return node;
        }

        private string GetDisplayValue(JToken token)
        {
            if (token is JValue v) return v.ToString();
            if (token is JObject) return "{...}";
            if (token is JArray arr) return $"[{arr.Count}]";
            return "";
        }

        private JToken? BuildToken(JsonNode node)
        {
            if (!node.IsEnabled) return null;

            if (node.NodeType == "value")
            {
                // Try to parse the display value as JSON to preserve type
                try
                {
                    if (string.IsNullOrWhiteSpace(node.DisplayValue))
                        return JValue.CreateNull();
                    
                    // Try to parse as number
                    if (double.TryParse(node.DisplayValue, out double numValue))
                    {
                        if (node.DisplayValue.Contains('.'))
                            return new JValue(numValue);
                        else
                            return new JValue((long)numValue);
                    }
                    
                    // Check for boolean
                    if (bool.TryParse(node.DisplayValue, out bool boolValue))
                        return new JValue(boolValue);
                    
                    // Check for null
                    if (node.DisplayValue.Equals("null", StringComparison.OrdinalIgnoreCase))
                        return JValue.CreateNull();
                    
                    // Default to string
                    return new JValue(node.DisplayValue);
                }
                catch
                {
                    return new JValue(node.DisplayValue);
                }
            }

            if (node.NodeType == "object")
            {
                var o = new JObject();
                foreach (var c in node.Children)
                {
                    var t = BuildToken(c);
                    if (t != null)
                    {
                        if (node.CollapseParent && t is JObject obj)
                        {
                            foreach (var p in obj.Properties())
                            {
                                o[p.Name] = p.Value;
                            }
                        }
                        else
                        {
                            o[c.Name] = t;
                        }
                    }
                }
                return o;
            }

            if (node.NodeType == "array")
            {
                var a = new JArray();
                foreach (var c in node.Children)
                {
                    var t = BuildToken(c);
                    if (t != null)
                    {
                        a.Add(t);
                    }
                }
                return a;
            }

            return null;
        }
    }
}

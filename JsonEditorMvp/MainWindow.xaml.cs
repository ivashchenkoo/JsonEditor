using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace JsonEditorMvp
{
	public partial class MainWindow : Window
	{
		private JsonNode _root;

		public MainWindow()
		{
			InitializeComponent();
		}

		#region Open JSON
		/// <summary>Open JSON file and build tree</summary>
		private void Open_Click(object sender, RoutedEventArgs e)
		{
			var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
			if (dlg.ShowDialog() != true)
			{
				return;
			}

			string json = File.ReadAllText(dlg.FileName);
			JToken token = JToken.Parse(json);

			_root = BuildNode("root", token);
			Tree.ItemsSource = new ObservableCollection<JsonNode> { _root };
		}
		#endregion

		#region Build Tree
		/// <summary>Recursively build tree nodes</summary>
		private JsonNode BuildNode(string name, JToken token, JsonNode parent = null)
		{
			var node = new JsonNode
			{
				Name = name,
				Token = token,
				Parent = parent,
				Children = new ObservableCollection<JsonNode>(),
				DisplayValue = GetDisplayValue(token)
			};

			if (token is JObject obj)
			{
				foreach (var p in obj.Properties())
				{
					node.Children.Add(BuildNode(p.Name, p.Value, node));
				}
			}
			else if (token is JArray arr)
			{
				int i = 0;
				foreach (var item in arr)
				{
					node.Children.Add(BuildNode($"[{i++}]", item, node));
				}
			}

			return node;
		}

		private string GetDisplayValue(JToken token)
		{
			if (token is JValue v) return v.ToString();
			if (token is JObject) return "{...}";
			if (token is JArray) return "[...]";
			return "";
		}
		#endregion

		#region CheckBox Click
		/// <summary>Handle single, shift, ctrl clicks on checkbox</summary>
		private void CheckBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (sender is not CheckBox cb) return;
			if (cb.DataContext is not JsonNode node) return;

			// SHIFT + click → toggle all same-name fields in array
			if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0)
			{
				if (node.Parent?.Token is JObject && node.Parent.Parent?.Token is JArray)
				{
					bool newState = !node.IsEnabled;
					foreach (var objNode in node.Parent.Parent.Children)
					{
						var prop = objNode.Children.FirstOrDefault(x => x.Name == node.Name);
						if (prop != null) prop.IsEnabled = newState;
					}
					e.Handled = true;
					RefreshTreeView();
					return;
				}
			}

			// CTRL + click → collapse parent, lift children
			if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
			{
				if (!node.CollapseParent)
				{
					LiftChildren(node);
					node.CollapseParent = true;
				}
				else
				{
					node.CollapseParent = false;
				}
				RefreshTreeView();
				e.Handled = true;
				return;
			}

			// SINGLE click → toggle this node
			node.IsEnabled = !node.IsEnabled;
			RefreshTreeView();
			e.Handled = true;
		}

		private void LiftChildren(JsonNode node)
		{
			if (node.Parent == null) return;

			int index = node.Parent.Children.IndexOf(node);
			if (index < 0) return;

			foreach (var child in node.Children.ToList())
			{
				child.Parent = node.Parent;
				node.Parent.Children.Insert(index + 1, child);
				index++;
			}

			node.Children.Clear();
			node.Parent.Children.Remove(node);
		}

		private void RefreshTreeView()
		{
			Tree.ItemsSource = null;
			Tree.ItemsSource = new ObservableCollection<JsonNode> { _root };
		}
		#endregion

		#region Save JSON
		/// <summary>Save JSON to file</summary>
		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (_root == null) return;

			var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json" };
			if (dlg.ShowDialog() != true) return;

			JToken token = BuildToken(_root);
			File.WriteAllText(dlg.FileName, token.ToString(Formatting.Indented));
		}

		private JToken BuildToken(JsonNode node)
		{
			if (!node.IsEnabled) return null;

			if (node.Token is JValue v) return v.DeepClone();

			if (node.Token is JObject)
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

			if (node.Token is JArray)
			{
				var a = new JArray();
				foreach (var c in node.Children)
				{
					var t = BuildToken(c);
					if (t != null)
					{
						if (node.CollapseParent && t is JObject obj)
						{
							a.Add(obj);
						}
						else
						{
							a.Add(t);
						}
					}
				}
				return a;
			}

			return null;
		}
		#endregion

		#region Replace Field Values
		/// <summary>Replace field values by keyword</summary>
		private void ButtonReplace_Click(object sender, RoutedEventArgs e)
		{
			string field = TextBoxFieldName.Text.Trim();
			string keyword = TextBoxKeyword.Text.Trim();
			string replacement = TextBoxReplacement.Text;

			if (string.IsNullOrEmpty(field) || string.IsNullOrEmpty(keyword))
			{
				MessageBox.Show("Field name and keyword are required.");
				return;
			}

			ReplaceFieldValues(_root, field, keyword, replacement);
		}

		private void ReplaceFieldValues(JsonNode node, string field, string keyword, string replacement)
		{
			if (node == null) return;

			if (node.Name.Equals(field, StringComparison.OrdinalIgnoreCase))
			{
				if (node.Token is JValue val && val.Type == JTokenType.String)
				{
					string str = val.ToString();
					if (str.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						val.Value = replacement;
						node.DisplayValue = replacement;
					}
				}
			}

			foreach (var c in node.Children)
			{
				ReplaceFieldValues(c, field, keyword, replacement);
			}

			RefreshTreeView();
		}
		#endregion

		#region Filter Array Items
		/// <summary>Handle operator selection change</summary>
		private void ComboBoxFilterOperator_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (ComboBoxFilterOperator == null || TextBlockFilterValue == null || TextBoxFilterValue == null)
				return;

			var selectedItem = ComboBoxFilterOperator.SelectedItem as ComboBoxItem;
			if (selectedItem == null) return;

			string operatorText = selectedItem.Content.ToString();

			// Hide value input for Is Empty and Is Not Empty
			if (operatorText == "Is Empty" || operatorText == "Is Not Empty")
			{
				TextBlockFilterValue.Visibility = Visibility.Collapsed;
				TextBoxFilterValue.Visibility = Visibility.Collapsed;
			}
			else
			{
				TextBlockFilterValue.Visibility = Visibility.Visible;
				TextBoxFilterValue.Visibility = Visibility.Visible;
			}
		}

		/// <summary>Filter array items by conditions</summary>
		private void ButtonFilter_Click(object sender, RoutedEventArgs e)
		{
			string fieldName = TextBoxFilterFieldName.Text.Trim();
			var selectedItem = ComboBoxFilterOperator.SelectedItem as ComboBoxItem;
			if (selectedItem == null) return;

			string operatorText = selectedItem.Content.ToString();
			string filterValue = TextBoxFilterValue.Text.Trim();

			if (string.IsNullOrEmpty(fieldName))
			{
				MessageBox.Show("Field name is required.");
				return;
			}

			// Value is not required for Is Empty and Is Not Empty
			if (string.IsNullOrEmpty(filterValue) && operatorText != "Is Empty" && operatorText != "Is Not Empty")
			{
				MessageBox.Show("Field name and value are required.");
				return;
			}

			if (_root == null)
			{
				MessageBox.Show("No JSON loaded.");
				return;
			}

			int count = FilterArrays(_root, fieldName, operatorText, filterValue);
			MessageBox.Show($"Filtered {count} array items. Non-matching items have been disabled.");
			RefreshTreeView();
		}

		/// <summary>Recursively filter arrays</summary>
		private int FilterArrays(JsonNode node, string fieldName, string operatorText, string filterValue)
		{
			int disabledCount = 0;

			if (node.Token is JArray && node.Children != null)
			{
				foreach (var arrayItem in node.Children)
				{
					if (arrayItem.Token is JObject)
					{
						var field = arrayItem.Children.FirstOrDefault(c =>
							c.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase));

						if (field != null && field.Token is JValue)
						{
							bool matches = EvaluateCondition(field.DisplayValue, operatorText, filterValue);
							if (!matches)
							{
								arrayItem.IsEnabled = false;
								disabledCount++;
							}
						}
					}
				}
			}

			// Recurse into children
			if (node.Children != null)
			{
				foreach (var child in node.Children)
				{
					disabledCount += FilterArrays(child, fieldName, operatorText, filterValue);
				}
			}

			return disabledCount;
		}

		/// <summary>Evaluate filter condition</summary>
		private bool EvaluateCondition(string value, string operatorText, string filterValue)
		{
			string valueLower = value.ToLower();
			string filterLower = filterValue?.ToLower() ?? "";

			switch (operatorText)
			{
				case "Equals":
					return valueLower == filterLower;
				case "Not Equals":
					return valueLower != filterLower;
				case "Contains":
					return valueLower.Contains(filterLower);
				case "Greater Than":
					if (double.TryParse(value, out double numValue) && double.TryParse(filterValue, out double numFilter))
						return numValue > numFilter;
					return false;
				case "Less Than":
					if (double.TryParse(value, out double numValue2) && double.TryParse(filterValue, out double numFilter2))
						return numValue2 < numFilter2;
					return false;
				case "Is Empty":
					return string.IsNullOrEmpty(value) || value == "null";
				case "Is Not Empty":
					return !string.IsNullOrEmpty(value) && value != "null";
				default:
					return false;
			}
		}
		#endregion

		#region Remove Time from DateTime
		/// <summary>Remove time from datetime fields</summary>
		private void ButtonRemoveTime_Click(object sender, RoutedEventArgs e)
		{
			string fieldName = TextBoxDateTimeFieldName.Text.Trim();

			if (string.IsNullOrEmpty(fieldName))
			{
				MessageBox.Show("Field name is required.");
				return;
			}

			if (_root == null)
			{
				MessageBox.Show("No JSON loaded.");
				return;
			}

			int count = RemoveTimeFromDateTime(_root, fieldName);
			MessageBox.Show($"Processed {count} datetime field(s). Time portion removed.");
			RefreshTreeView();
		}

		/// <summary>Recursively remove time from datetime fields</summary>
		private int RemoveTimeFromDateTime(JsonNode node, string fieldName)
		{
			int count = 0;

			if (node == null) return count;

			if (node.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase))
			{
				if (node.Token is JValue val)
				{
					string dateOnly = ExtractDateOnly(val.ToString());
					if (dateOnly != null)
					{
						val.Value = dateOnly;
						node.DisplayValue = dateOnly;
						count++;
					}
				}
			}

			if (node.Children != null)
			{
				foreach (var child in node.Children)
				{
					count += RemoveTimeFromDateTime(child, fieldName);
				}
			}

			return count;
		}

		/// <summary>Extract date only from datetime string</summary>
		private string ExtractDateOnly(string value)
		{
			try
			{
				// Try to parse as datetime
				if (DateTime.TryParse(value, out DateTime date))
				{
					// Return date only in YYYY-MM-DD format
					return date.ToString("yyyy-MM-dd");
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		#endregion

		#region Column Values
		/// <summary>Show all values for a column</summary>
		private void ButtonShowColumnValues_Click(object sender, RoutedEventArgs e)
		{
			string fieldName = TextBoxColumnFieldName.Text.Trim();

			if (string.IsNullOrEmpty(fieldName))
			{
				MessageBox.Show("Field name is required.");
				return;
			}

			if (_root == null)
			{
				MessageBox.Show("No JSON loaded.");
				return;
			}

			var values = new List<string>();
			CollectFieldValues(_root, fieldName, values);

			var uniqueValues = values.Distinct().OrderBy(v => v).ToList();

			if (uniqueValues.Count == 0)
			{
				TextBlockColumnResults.Text = $"No values found for field \"{fieldName}\"";
			}
			else
			{
				var result = $"Field: {fieldName}\n";
				result += $"Total occurrences: {values.Count}\n";
				result += $"Unique values: {uniqueValues.Count}\n\n";

				foreach (var val in uniqueValues)
				{
					int count = values.Count(v => v == val);
					result += $"• {val} ({count}x)\n";
				}

				TextBlockColumnResults.Text = result;
			}
		}

		/// <summary>Collect all values for a specific field name</summary>
		private void CollectFieldValues(JsonNode node, string fieldName, List<string> values)
		{
			if (node == null) return;

			if (node.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase))
			{
				if (node.Token is JValue && !string.IsNullOrEmpty(node.DisplayValue))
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
		#endregion
	}
}
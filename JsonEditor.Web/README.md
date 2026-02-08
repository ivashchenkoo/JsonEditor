# JSON Editor - Web Application

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=flat&logo=.net&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=flat&logo=bootstrap&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-ES6+-F7DF1E?style=flat&logo=javascript&logoColor=black)
![Newtonsoft.Json](https://img.shields.io/badge/Newtonsoft-Json-00ADD8?style=flat)

A web-based JSON editor that allows you to visualize, manipulate, and transform JSON data through an interactive tree interface.

---

## 📑 Table of Contents

- [What is JSON Editor?](#what-is-json-editor)
- [Key Features](#key-features)
- [Common Use Cases](#common-use-cases)
- [Quick Reference](#quick-reference)
- [Data Safety](#data-safety)

---

## What is JSON Editor?

JSON Editor is a web application designed to make working with JSON files easy and intuitive. Whether you need to clean data, filter records, modify values, or simply explore complex JSON structures, this tool provides a visual, point-and-click interface to accomplish your tasks.

---

## Key Features

### 📤 Load JSON Data
- **Upload Files** - Browse and upload JSON files from your computer
- **Paste JSON** - Copy and paste JSON text directly into the editor
- **Instant Visualization** - See your JSON as an interactive tree structure

### 🌲 Interactive Tree View
- **Expandable Nodes** - Click to expand/collapse objects and arrays
- **Visual Structure** - Objects shown as `{...}`, arrays as `[count]`, values displayed inline
- **Deep Nesting** - Handle complex, deeply nested JSON structures
- **Quick Navigation** - Expand All / Collapse All buttons for fast browsing

### ✏️ Edit Values
- **Inline Editing** - Click any value to edit it directly
- **Live Updates** - Changes reflect immediately in the preview
- **Type Preservation** - Numbers, booleans, and strings handled correctly

### ✅ Enable/Disable Fields
- **Checkboxes** - Every field has a checkbox to include or exclude it
- **Visual Indicators** - Disabled fields appear grayed out with strikethrough
- **Selective Export** - Only enabled fields are included when saving

### 🔄 Replace Field Values
Find and replace values across your entire JSON structure.

**Example:**
- Field: `email`
- Find: `@example.com`
- Replace: `@company.com`
- **Result:** All email addresses updated at once

### 🔍 Filter Array Items
Remove unwanted items from arrays based on conditions.

**Operators:**
- **Equals** - Keep items where field equals a value
- **Not Equals** - Remove items where field equals a value
- **Contains** - Keep items where field contains text
- **Greater Than** - Filter numbers greater than a value
- **Less Than** - Filter numbers less than a value
- **Is Empty** - Find items with empty fields
- **Is Not Empty** - Remove items with empty fields

**Example:**
```
Filter employees where:
- department = "Engineering"
- salary > 90000
- email Is Not Empty
```

### 📊 Column Analysis
View all unique values for any field across your JSON.

**Shows:**
- Total occurrences
- Number of unique values
- List of values with frequency counts
- Sorted alphabetically

**Example Output:**
```
Field: department
Total: 50 employees
Unique: 3 departments

• Engineering (30x)
• Marketing (12x)
• Sales (8x)
```

### 📅 Remove Time from DateTime
Convert datetime fields to date-only format.

**Converts:**
- `"2024-01-15T14:30:00Z"` → `"2024-01-15"`
- `"01/15/2024 2:30 PM"` → `"2024-01-15"`
- `"2024-01-15 14:30:00"` → `"2024-01-15"`

**Use Cases:**
- Remove precise timestamps for privacy
- Prepare dates for database import
- Simplify dates for reports

### 🎯 Advanced Operations

#### Shift+Click: Batch Toggle
Hold **Shift** and click a checkbox to toggle the same field across all objects in an array.

**Example:**
```json
{
  "users": [
    {"name": "John", "email": "john@test.com", "phone": "555-1234"},
    {"name": "Jane", "email": "jane@test.com", "phone": "555-5678"}
  ]
}
```
Shift+Click on `email` in the first user → All `email` fields toggle together

#### Ctrl+Click: Flatten Structure
Hold **Ctrl** and click a checkbox to collapse a parent node and lift its children.

**Example:**
```json
// Before
{
  "user": {
    "details": {
      "name": "John",
      "email": "john@test.com"
    }
  }
}

// After Ctrl+Click on "details"
{
  "user": {
    "name": "John",
    "email": "john@test.com"
  }
}
```

### 💾 Save Modified JSON
- **One-Click Download** - Click "Save JSON" to download your modified file
- **Clean Output** - Only enabled fields included
- **Formatted** - Properly indented and readable
- **Preserves Structure** - All your changes applied correctly

### 👁️ Live Preview
- **Real-Time Updates** - See changes instantly as you edit
- **Preview Panel** - Shows the exact JSON that will be saved
- **Verify Changes** - Check your work before downloading

---

## Common Use Cases

### 🧹 Data Cleaning
**Scenario:** API response has extra metadata you don't need

**Solution:**
1. Upload the JSON
2. Uncheck unwanted fields
3. Use Shift+Click to remove fields from all array items
4. Save cleaned data

### 🔐 Privacy & Security
**Scenario:** Share employee data without sensitive information

**Solution:**
1. Upload employee JSON
2. Disable SSN, salary, and address fields
3. Remove time from hire dates
4. Save anonymized data

### 📊 Data Analysis
**Scenario:** Understand what values exist in your data

**Solution:**
1. Upload JSON file
2. Use Column Values to analyze each field
3. Identify typos or inconsistencies
4. Use Replace to fix issues

### 🎯 Data Filtering
**Scenario:** Extract specific records from a large dataset

**Solution:**
1. Upload JSON with many records
2. Filter Array Items by your criteria
3. Example: Keep only active users from Engineering
4. Save filtered subset

### 🔄 Bulk Updates
**Scenario:** Update email domain for all users

**Solution:**
1. Upload user data
2. Replace Field Values:
   - Field: `email`
   - Find: `@oldcompany.com`
   - Replace: `@newcompany.com`
3. Save updated JSON

### 📅 Date Standardization
**Scenario:** Database needs dates without timestamps

**Solution:**
1. Upload JSON with datetime fields
2. Remove Time from DateTime for each date field
3. All dates converted to YYYY-MM-DD format
4. Save for database import

---

## Quick Reference

### Keyboard Shortcuts
- **Shift + Click** - Toggle field across array
- **Ctrl + Click** - Collapse parent, lift children

### Filter Operators
- `Equals` - Exact match
- `Not Equals` - Exclude matches
- `Contains` - Substring search
- `Greater Than` - Numeric >
- `Less Than` - Numeric <
- `Is Empty` - Empty/null/undefined
- `Is Not Empty` - Has a value

### Date Format
- **Input:** Any standard datetime format
- **Output:** Always `YYYY-MM-DD`

---

## Data Safety

### Your Privacy
- ✅ No data sent to servers (client-side processing)
- ✅ No cookies or tracking
- ✅ No data storage
- ✅ Files processed in your browser only

---

**JSON Editor** - Making JSON manipulation simple and visual.

*Transform your JSON data with ease.* 🚀

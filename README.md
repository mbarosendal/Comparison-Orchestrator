# 📘 ComparisonOrchestrator

A C#–based Power Automate Desktop (PAD) custom action used to compare two sets of files using different strategies (DateTime, ContentHash, Version). The action returns a full result table with evaluation flags such as `FileExists`, `ShouldUpload`, and `Reason`.

Note

***

## Features

*   Accepts input as **two DataTables** (`FirstFilesTable` and `SecondFilesTable`)
*   Supports comparison by:
    *   **Content hash**
    *   **Date/time**
    *   **Version numbers**
*   Built‑in extensibility via modular strategies
*   Returns a full result DataTable with:
    *   `FileName`
    *   `FileExists`
    *   `ShouldUpload`
    *   `Reason`
*   Contains a test project, "LocalTest," with simple, extendable tests for each strategy.

***

Absolutely — here is a **compact Notes section** you can drop into your README right after the introduction.  
It’s short, clear, and explains **exactly how the DateTime and Version strategies work**, what formats are supported, and what corner cases users should be aware of.

You can paste this directly under your intro.

***

# 📝 Notes on Comparison Logic

Below is a short overview of how each strategy works and what formats or edge cases to be aware of.

***

## ⏱ DateTime Comparison (DateTimeStrategy)

The DateTime strategy compares two timestamps and decides:

*   **ShouldUpload = true** → source timestamp is newer
*   **ShouldUpload = false** → destination timestamp is equal or newer

### **Format Support**

The parser accepts **many formats**, including:

✔ **ISO / Invariant**

*   `yyyy-MM-dd`
*   `yyyy-MM-dd HH:mm:ss`
*   `yyyy-MM-ddTHH:mm:ssZ`
*   `yyyy-MM-ddTHH:mm:ss.fffZ`

✔ **Danish formats** (priority)

*   `20. feb 2026, 17:24`
*   `dd-MM-yyyy`
*   `dd/MM/yyyy`
*   `dd.MM.yyyy`
*   With or without time

✔ **US formats**

*   `M/d/yyyy h:mm tt`
*   `MM/dd/yyyy h:mm:ss tt`

### **Parsing Priority**

The parser tests formats in this order:

1.  **Invariant formats**
2.  **Danish formats** (preferred over US)
3.  **US formats**
4.  `DateTime.TryParse` fallback (DA → US → invariant)

This means an ambiguous date like **02/03/2026** is treated as:

*   **3rd of February** under Danish rules (preferred)
*   Only if that fails, as US (March 2nd)

### **Invalid or Missing Timestamps**

If either timestamp cannot be parsed:

*   `FileExists = true`
*   `ShouldUpload = true`
*   `Reason = "Missing or invalid timestamp"`

This ensures uncertain comparisons default to *safe upload*.

***

## 🔢 Version Comparison (VersionStrategy)

The version strategy detects and compares multiple version formats:

### **Supported Version Types**

✔ **Letter versions**

*   `"A"`, `"b"` (case-insensitive)

✔ **Integer versions**

*   `"1"`, `"42"`

✔ **Decimal versions**  
Supports both separators:

*   `"1.0"`
*   `"2,5"`

✔ **Dotted versions**

*   `"1.0.0"`
*   `"2.5.1"`

### **Detection Logic (in order)**

1.  Single letter → `Letter`
2.  Valid `Version` object → `DottedVersion`
3.  Integer (DA or invariant) → `Integer`
4.  Decimal (DA or invariant) → `Decimal`
5.  Otherwise → `Unknown`

### **Comparison Rules**

*   Letter → alphabetical (`a < b`)
*   Integer → numeric
*   Decimal → numeric using culture‑safe parsing
*   DottedVersion → `Version.CompareTo()`
*   Unknown → upload to be safe

### **Invalid / Mismatched Types**

If source and destination versions are:

*   Different types (e.g., `"1"` vs `"1.0"`)
*   Not parseable

Then:

*   `ShouldUpload = true`
*   `Reason = "Version types differ or unknown (Integer & Decimal)"`

This prevents silent mismatches.

***

## 📌 Summary

Strategies are designed to safely handle:

*   Missing values
*   Invalid formats
*   Cross‑culture date/number formats
*   User input variation common in Power Automate flows

Whenever values are unclear, the orchestrator defaults to:

👉 **"Upload to be safe"**

## Usage in Power Automate Desktop

### 1. **Prepare your input tables**

You must supply **two DataTables**:

#### **FirstFilesTable**

Columns:

*   `FileName` — the name of the file
*   `Value` — the value used for comparison, either:
    *   DateTime
    *   Hash
    *   Version

#### **SecondFilesTable**

Same structure as FirstFilesTable:

*   `FileName`
*   `Value`

📌 *Order of comparison is ALWAYS:*  
**First file vs. Second file**

***

### 2. **Call the FileComparison action**

In the PAD UI, choose:

*   **FirstFilesTable** → your first table
*   **SecondFilesTable** → your second table
*   **ComparisonStrategy** → one of:
    *   `DateTime`
    *   `ContentHash`
    *   `Version`

***

### 3. **Output**

The action will return:

#### **ResultMessage**

A human and machine‑readable summary or error message.

#### **ResultsTable**

A DataTable containing:

| Column         | Meaning                                                    |
| -------------- | ---------------------------------------------------------- |
| `FileName`     | The file being evaluated                                   |
| `FileExists`   | Whether file exists in the destination table               |
| `ShouldUpload` | `True` if the first file should be uploaded or overwritten |
| `Reason`       | Explanation of the decision                                |

Example row:

    FileName      = "report.pdf"
    FileExists    = True
    ShouldUpload  = False
    Reason        = "Content hash matches"

This makes it easy to build conditional flows in PAD (e.g., only upload when `ShouldUpload` = True).

***

## 🧩 Adding New Comparison Strategies (C#)

The architecture  supports scalable strategy injection via **StrategyFactory**.  
Creating a new strategy is easy:

***

### **1. Create a new strategy class**

Copy the template:

**\_StrategyTemplate.cs**  
(or create a new file)

Example:

```csharp
public class MyNewStrategy : IComparisonStrategy
{
    public List<ResultModel> Compare(List<FilePair> files)
    {
        var results = new List<ResultModel>();

        foreach (var pair in files)
        {
            // 1. Missing destination file
            if (pair.Destination == null)
            {
                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = false,
                    ShouldUpload = true,
                    Reason = "File missing in destination"
                });
                continue;
            }

            // 2. Custom logic here
            bool shouldUpload = MyCustomComparison(pair.Source.Value, pair.Destination.Value);

            results.Add(new ResultModel
            {
                FileName = pair.FileName,
                FileExists = true,
                ShouldUpload = shouldUpload,
                Reason = shouldUpload ? "Different" : "Match"
            });
        }

        return results;
    }
}
```

***

### **2. Register the new strategy in StrategyFactory.cs**

Add a new case:

```csharp
case "MyNewStrategy":
    return new MyNewStrategy();
```

***

### **3. Add it to the PAD dropdown**

In `FileComparison`:

```csharp
SuggestedValues = new[] { "DateTime", "ContentHash", "Version", "MyNewStrategy" }
```

***

### That’s it — your strategy is now fully integrated.

***
Feel free to extend the orchestrator with:

*   New comparison strategies
*   Additional parsers
*   Data validation
*   Better diagnostics

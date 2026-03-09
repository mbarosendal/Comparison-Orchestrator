# 📘 ComparisonOrchestrator

A C#–based Power Automate Desktop (PAD) custom action used to compare two sets of files using different strategies (DateTime, ContentHash, Version). The action returns a full result table with evaluation flags such as `FileExists`, `ShouldUpload`, and `Reason`.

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

***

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

### **2. Register the new strategy in StrategyFactory**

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

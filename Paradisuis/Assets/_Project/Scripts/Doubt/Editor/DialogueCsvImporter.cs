using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Paradisius.Doubt.Editor
{
    /// <summary>
    /// Imports dialogue CSV rows into one ordered DialoguePool asset per pool.
    /// </summary>
    public static class DialogueCsvImporter
    {
        private const string CsvFileName = "Doubt_Dialogue_Level1.csv";
        private const string DialogueFolderPath = "Assets/_Project/Data/Dialogue";
        private const string PoolFolderPath = DialogueFolderPath + "/Pools";

        private struct CsvLine
        {
            public int Order;
            public int SourceIndex;
            public string Text;
        }

        /// <summary>
        /// Creates or updates DialoguePool assets from the level dialogue CSV.
        /// </summary>
        [MenuItem("Paradisius/Import Dialogue CSV")]
        public static void Import()
        {
            string csvPath = Path.Combine(
                Application.dataPath,
                "_Project",
                "Data",
                "Dialogue",
                CsvFileName);

            if (!File.Exists(csvPath))
            {
                Debug.LogError(
                    "Dialogue CSV not found at " + DialogueFolderPath + "/" + CsvFileName + ".");
                return;
            }

            Dictionary<string, List<CsvLine>> pools = ReadPools(File.ReadAllText(csvPath));
            EnsurePoolFolder();
            ImportPools(pools);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static Dictionary<string, List<CsvLine>> ReadPools(string csv)
        {
            List<List<string>> rows = ParseCsv(csv);
            if (rows.Count == 0)
            {
                throw new FormatException("The dialogue CSV is empty.");
            }

            List<string> headers = rows[0];
            if (headers.Count > 0)
            {
                headers[0] = headers[0].TrimStart('\uFEFF');
            }

            int poolColumn = FindColumn(headers, "pool");
            int orderColumn = FindColumn(headers, "order");
            int textColumn = FindColumn(headers, "text");
            int requiredColumn = Math.Max(poolColumn, Math.Max(orderColumn, textColumn));

            var pools = new Dictionary<string, List<CsvLine>>(StringComparer.Ordinal);
            for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
            {
                List<string> row = rows[rowIndex];
                if (row.Count <= requiredColumn)
                {
                    throw new FormatException(
                        "Dialogue CSV record " + (rowIndex + 1) + " is missing a required column.");
                }

                string poolName = row[poolColumn].Trim();
                string text = row[textColumn];
                int order;
                if (string.IsNullOrEmpty(poolName))
                {
                    throw new FormatException(
                        "Dialogue CSV record " + (rowIndex + 1) + " has an empty pool name.");
                }

                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new FormatException(
                        "Dialogue CSV record " + (rowIndex + 1) + " has empty dialogue text.");
                }

                if (!int.TryParse(
                        row[orderColumn].Trim(),
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out order)
                    || order < 0)
                {
                    throw new FormatException(
                        "Dialogue CSV record " + (rowIndex + 1) + " has an invalid order value.");
                }

                List<CsvLine> lines;
                if (!pools.TryGetValue(poolName, out lines))
                {
                    lines = new List<CsvLine>();
                    pools.Add(poolName, lines);
                }

                lines.Add(new CsvLine
                {
                    Order = order,
                    SourceIndex = rowIndex,
                    Text = text
                });
            }

            if (pools.Count == 0)
            {
                throw new FormatException("The dialogue CSV contains no dialogue records.");
            }

            return pools;
        }

        private static int FindColumn(List<string> headers, string columnName)
        {
            for (int index = 0; index < headers.Count; index++)
            {
                if (string.Equals(
                        headers[index].Trim(),
                        columnName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            throw new FormatException("The dialogue CSV is missing the '" + columnName + "' column.");
        }

        private static List<List<string>> ParseCsv(string csv)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool insideQuotes = false;

            for (int index = 0; index < csv.Length; index++)
            {
                char character = csv[index];
                if (insideQuotes)
                {
                    if (character == '"')
                    {
                        if (index + 1 < csv.Length && csv[index + 1] == '"')
                        {
                            field.Append('"');
                            index++;
                        }
                        else
                        {
                            insideQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(character);
                    }

                    continue;
                }

                if (character == '"')
                {
                    if (field.Length != 0)
                    {
                        throw new FormatException("Unexpected quote in an unquoted CSV field.");
                    }

                    insideQuotes = true;
                }
                else if (character == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (character == '\r' || character == '\n')
                {
                    if (character == '\r'
                        && index + 1 < csv.Length
                        && csv[index + 1] == '\n')
                    {
                        index++;
                    }

                    AddRecord(rows, row, field);
                    row = new List<string>();
                }
                else
                {
                    field.Append(character);
                }
            }

            if (insideQuotes)
            {
                throw new FormatException("The dialogue CSV ends inside a quoted field.");
            }

            if (row.Count > 0 || field.Length > 0)
            {
                AddRecord(rows, row, field);
            }

            return rows;
        }

        private static void AddRecord(
            List<List<string>> rows,
            List<string> row,
            StringBuilder field)
        {
            row.Add(field.ToString());
            field.Clear();

            bool isBlank = true;
            for (int index = 0; index < row.Count; index++)
            {
                if (!string.IsNullOrWhiteSpace(row[index]))
                {
                    isBlank = false;
                    break;
                }
            }

            if (!isBlank)
            {
                rows.Add(row);
            }
        }

        private static void EnsurePoolFolder()
        {
            if (!AssetDatabase.IsValidFolder(PoolFolderPath))
            {
                AssetDatabase.CreateFolder(DialogueFolderPath, "Pools");
            }
        }

        private static void ImportPools(Dictionary<string, List<CsvLine>> pools)
        {
            var assetNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var poolNames = new List<string>(pools.Keys);
            poolNames.Sort(StringComparer.Ordinal);

            AssetDatabase.StartAssetEditing();
            try
            {
                for (int poolIndex = 0; poolIndex < poolNames.Count; poolIndex++)
                {
                    string poolName = poolNames[poolIndex];
                    List<CsvLine> csvLines = pools[poolName];
                    bool hasOrderedLines = false;
                    bool hasUnorderedLines = false;

                    for (int lineIndex = 0; lineIndex < csvLines.Count; lineIndex++)
                    {
                        if (csvLines[lineIndex].Order == 0)
                        {
                            hasUnorderedLines = true;
                        }
                        else
                        {
                            hasOrderedLines = true;
                        }
                    }

                    if (hasOrderedLines && hasUnorderedLines)
                    {
                        throw new FormatException(
                            "Pool '" + poolName + "' mixes order 0 with numbered sequence entries.");
                    }

                    csvLines.Sort((left, right) =>
                    {
                        int orderComparison = left.Order.CompareTo(right.Order);
                        return orderComparison != 0
                            ? orderComparison
                            : left.SourceIndex.CompareTo(right.SourceIndex);
                    });

                    string assetName = MakeAssetName(poolName);
                    string existingPoolName;
                    if (assetNames.TryGetValue(assetName, out existingPoolName)
                        && !string.Equals(existingPoolName, poolName, StringComparison.Ordinal))
                    {
                        throw new FormatException(
                            "Pool names '" + existingPoolName + "' and '" + poolName
                            + "' produce the same asset filename.");
                    }

                    assetNames[assetName] = poolName;
                    string assetPath = PoolFolderPath + "/" + assetName + ".asset";
                    UnityEngine.Object existingAsset = AssetDatabase.LoadMainAssetAtPath(assetPath);
                    DialoguePool pool = existingAsset as DialoguePool;
                    if (existingAsset != null && pool == null)
                    {
                        throw new InvalidOperationException(
                            "Cannot update dialogue pool because a different asset already exists at "
                            + assetPath + ".");
                    }

                    bool createAsset = pool == null;
                    if (createAsset)
                    {
                        pool = ScriptableObject.CreateInstance<DialoguePool>();
                    }

                    SetPoolLines(pool, csvLines);
                    if (createAsset)
                    {
                        AssetDatabase.CreateAsset(pool, assetPath);
                    }
                    else
                    {
                        EditorUtility.SetDirty(pool);
                    }

                    Debug.Log(
                        "Imported " + csvLines.Count + " lines for pool '" + poolName + "'.",
                        pool);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }

        private static void SetPoolLines(DialoguePool pool, List<CsvLine> csvLines)
        {
            var serializedPool = new SerializedObject(pool);
            SerializedProperty lines = serializedPool.FindProperty("lines");
            if (lines == null || !lines.isArray)
            {
                throw new InvalidOperationException(
                    "DialoguePool does not expose its serialized lines list.");
            }

            lines.arraySize = csvLines.Count;
            for (int index = 0; index < csvLines.Count; index++)
            {
                lines.GetArrayElementAtIndex(index).stringValue = csvLines[index].Text;
            }

            serializedPool.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string MakeAssetName(string poolName)
        {
            var assetName = new StringBuilder(poolName.Length);
            for (int index = 0; index < poolName.Length; index++)
            {
                char character = poolName[index];
                assetName.Append(
                    char.IsLetterOrDigit(character) || character == '_' || character == '-'
                        ? character
                        : '_');
            }

            if (assetName.Length == 0)
            {
                throw new FormatException("A dialogue pool has no valid filename characters.");
            }

            return assetName.ToString();
        }
    }
}

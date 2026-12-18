using System;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

public class ItemJsonImporter : EditorWindow
{
    private DefaultAsset source;
    private DefaultAsset destination;
    private string result;

    [MenuItem("Tools/Item JSON Importer")]
    public static void Open()
    {
        GetWindow<ItemJsonImporter>("Item JSON Importer").minSize = new Vector2(380, 170);
    }

    private void OnEnable()
    {
        source = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/ItemJson");
        destination = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Items");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space();
        source = (DefaultAsset)EditorGUILayout.ObjectField("Папка с JSON", source, typeof(DefaultAsset), false);
        destination = (DefaultAsset)EditorGUILayout.ObjectField("Папка с предметами", destination, typeof(DefaultAsset), false);
        string input = AssetDatabase.GetAssetPath(source);
        string output = AssetDatabase.GetAssetPath(destination);

        if (!AssetDatabase.IsValidFolder(input) || !AssetDatabase.IsValidFolder(output) ||
            !(output == "Assets" || output.StartsWith("Assets/")))
        {
            EditorGUILayout.HelpBox("Выбери папки в Assets.", MessageType.Warning);
            return;
        }

        EditorGUILayout.HelpBox("Предметы с тем же именем файла будут обновлены.", MessageType.Info);
        if (GUILayout.Button("Импортировать", GUILayout.Height(28)))
            Import(input, output);

        if (result != null) EditorGUILayout.LabelField(result);
    }

    private void Import(string input, string output)
    {
        int imported = 0;
        int errors = 0;

        foreach (string file in Directory.GetFiles(input))
        {
            if (!file.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                ImportItem(file, output);
                imported++;
            }
            catch (Exception e)
            {
                errors++;
                Debug.LogWarning(Path.GetFileName(file) + ": " + e.Message);
            }
        }

        result = $"Импортировано: {imported}. Ошибок: {errors}.";
    }

    private static void ImportItem(string file, string output)
    {
        var json = JObject.Parse(File.ReadAllText(file));
        string title = (string)json["displayName"];
        string type = (string)json["type"];
        if (json["displayName"]?.Type != JTokenType.String || string.IsNullOrWhiteSpace(title))
            throw new FormatException("Нужно указать название предмета.");
        if (type == null || !Enum.IsDefined(typeof(ItemType), type))
            throw new FormatException("Неизвестный тип предмета.");
        if (json["repairAmount"]?.Type != JTokenType.Integer || (int)json["repairAmount"] < 0)
            throw new FormatException("repairAmount должен быть целым числом от 0.");

        string path = output + "/" + Path.GetFileNameWithoutExtension(file) + ".asset";
        var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
        bool create = item == null;
        if (create && File.Exists(path))
            throw new IOException("Файл уже занят другим ассетом.");

        if (create) item = CreateInstance<ItemDefinition>();
        else Undo.RecordObject(item, "Импорт предмета");

        item.displayName = title.Trim();
        item.type = (ItemType)Enum.Parse(typeof(ItemType), type);
        item.repairAmount = (int)json["repairAmount"];

        if (create) AssetDatabase.CreateAsset(item, path);
        else
        {
            EditorUtility.SetDirty(item);
            AssetDatabase.SaveAssetIfDirty(item);
        }
    }
}
